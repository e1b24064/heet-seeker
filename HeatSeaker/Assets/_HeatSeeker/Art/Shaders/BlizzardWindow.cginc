#ifndef HEATSEEKER_BLIZZARD_WINDOW_INCLUDED
#define HEATSEEKER_BLIZZARD_WINDOW_INCLUDED

// 地面の高さ（m）。1階の床より少し低い。2階の窓からは、見下ろす形になる
#define GROUND_HEIGHT -0.4
#define SNOW_LAYERS 9
#define HILLS 5
#define TREE_KINDS 8.0
// 館の1マスと、階の高さ（m）。RoomCatalogと同じ
#define CELL 1.5
#define STOREY 3.2
// これより遠い館の壁は、吹雪で見えない
#define FOOTPRINT_STEPS 40
#define NOTHING 1000.0
// 屋根が、軒から1マス入るごとに高くなる長さ（m）。1階だけの所は、緩くする
#define LOW_ROOF_RISE 1.2
#define HIGH_ROOF_RISE 1.9
// 1マスの中で、屋根に当たる所を探す回数
#define ROOF_STEPS 4
// 壁の上に垂れた、軒先の瓦の高さ（m）
#define EAVE_HEIGHT 0.6
// 雪明かりの色
#define SNOW_LIGHT float3(0.80, 0.92, 1.15)
// 高さ5mの木を、512ピクセルで描いてある
#define TREE_PIXELS_PER_METER 102.0

sampler2D _Trees;       // 雪の積もった木を横に8本。明るさと、濃さ（A）
sampler2D _Mountains;   // ぐるっと一周分の山。明るさと、山か空か（A）
sampler2D _Footprint;   // 館を真上から見た図。中身はFootprintMapを見る
float4 _FootprintArea;  // xy：図の南西の角（m）　zw：図の大きさ（マス）。0なら館はない
float _ScenerySeed;     // 館ごとに、違う景色にする（MansionBuilderが配る）

float Hash(float2 p)
{
    float3 q = frac(float3(p.x, p.y, p.x) * 0.1031);
    q += dot(q, q.yzx + 33.33);
    return frac((q.x + q.y) * q.z);
}

// なめらかなむら。0〜1
float Noise(float2 p)
{
    float2 cell = floor(p);
    float2 f = frac(p);
    f = f * f * (3.0 - 2.0 * f);
    return lerp(lerp(Hash(cell), Hash(cell + float2(1.0, 0.0)), f.x),
        lerp(Hash(cell + float2(0.0, 1.0)), Hash(cell + float2(1.0, 1.0)), f.x), f.y);
}

// 窓からawayだけ離れた、窓と平行な面に降る雪。風に流れて、斜めの筋になる
float Snow(float2 at, float away, float seed, float time, float wind)
{
    float size = 0.06 + 0.032 * away;
    float2 drift = float2(5.0, -1.3 - 0.9 * Hash(float2(seed, 5.0))) * (0.75 + 0.5 * Hash(float2(seed, 3.0))) * wind;
    float2 moved = at - drift * time;
    // 気流のむらで、列がそろわないようにする
    moved += (float2(Noise(moved * 0.55 + seed * 3.1), Noise(moved * 0.55 - seed * 7.7)) - 0.5) * 0.9;

    // 風の向きに沿って、引き伸ばす
    float2 along = normalize(drift);
    float2 grid = float2(dot(moved, along) / (size * 4.5), dot(moved, float2(-along.y, along.x)) / size) + seed * 17.3;
    float2 cell = floor(grid);
    float random = Hash(cell + 7.1);
    float2 offset = (float2(Hash(cell), Hash(cell + 31.7)) - 0.5) * float2(0.3, 0.7);
    float2 from = frac(grid) - 0.5 - offset;
    float thin = 0.05 + 0.13 * frac(random * 7.0);
    float flake = saturate(1.0 - abs(from.y) / thin) * saturate(1.0 - abs(from.x) / (0.12 + 0.25 * frac(random * 13.0)));
    return flake * step(0.5, random) * (0.35 + 0.65 * frac(random * 29.0));
}

// 木が立つ地面の高さ。奥へ行くほど、起伏が大きくなる
float GroundAt(float x, float away)
{
    float2 at = float2(x * 0.11, away * 0.23) + _ScenerySeed;
    return GROUND_HEIGHT + (Noise(at) - 0.45) * (0.5 + away * 0.075) + (Noise(at * 3.7) - 0.5) * 0.25 + away * 0.012;
}

// 絵の中から1本選んで立てる。xが明るさ、yが濃さ
float2 TreeSprite(float2 at, float random, float height, float blur)
{
    // 幅は、高さの半分
    float2 uv = float2(at.x / (height * 0.5) + 0.5, at.y / height);
    if (uv.x < 0.01 || uv.x > 0.99 || uv.y < 0.0 || uv.y > 0.99) return 0.0;

    if (frac(random * 37.0) > 0.5) uv.x = 1.0 - uv.x;
    float kind = floor(frac(random * 11.0) * TREE_KINDS);
    return tex2Dlod(_Trees, float4((kind + uv.x) / TREE_KINDS, uv.y, 0.0, blur)).ra;
}

// 図の1マス。xが階の数、yが館までの距離（m）、zwが1階と2階の窓
float4 FootprintAt(float2 cell)
{
    float4 read = tex2Dlod(_Footprint, float4((cell + 0.5) / _FootprintArea.zw, 0.0, 0.0)) * 255.0;
    // rには、階の数と一緒に、屋根の高さも入っている
    return float4(read.x - 4.0 * floor((read.x + 0.5) / 4.0), read.y / 16.0 * CELL, read.z, read.w);
}

// マスの南西の角の、屋根の高さ（軒から何マス入ったか）
float RoofCornerAt(float2 cell)
{
    return floor((tex2Dlod(_Footprint, float4((cell + 0.5) / _FootprintArea.zw, 0.0, 0.0)).x * 255.0 + 0.5) / 4.0);
}

// マスの中の場所の、屋根の高さと傾き。xが高さ、yzが東と北への傾き
// cornersは、南西、南東、北西、北東の角。高さの差が大きい方の対角線で折ると、寄棟の形になる
float3 RoofAt(float4 corners, float2 at)
{
    bool isFlipped = abs(corners.x - corners.w) < abs(corners.y - corners.z);
    if (isFlipped)
    {
        corners = corners.yxwz;
        at.x = 1.0 - at.x;
    }
    float2 slope = at.x > at.y
        ? float2(corners.y - corners.x, corners.w - corners.y)
        : float2(corners.w - corners.z, corners.z - corners.x);
    float height = corners.x + dot(slope, at);
    return float3(height, isFlipped ? -slope.x : slope.x, slope.y);
}

// 赤い瓦。雪が、所々に積もっている。acrossは軒に沿った場所、upは軒から屋根に沿って上った長さ（m）
float3 Tiles(float across, float up)
{
    float row = floor(up / 0.27);
    float column = across / 0.3 + frac(row * 0.5);
    float shade = 0.7 + 0.5 * Hash(float2(floor(column), row));
    // 瓦の下の端の影と、隣との境目
    if (frac(up / 0.27) < 0.2) shade *= 0.35;
    if (frac(column) < 0.1) shade *= 0.55;

    float cover = Noise(float2(across * 0.55, up * 1.1) + 11.0) * 0.6 + Noise(float2(across * 1.9, up * 3.1)) * 0.4;
    return lerp(float3(0.105, 0.0085, 0.0072) * shade, SNOW_LIGHT * 0.085, smoothstep(0.6, 0.66, cover));
}

// 傾いた屋根の色。placeは真上から見た場所（m）
float3 RoofColor(float3 roof, float2 place, float rise)
{
    // 棟の上の平らな所には、雪が残る
    if (max(abs(roof.y), abs(roof.z)) < 0.5) return SNOW_LIGHT * 0.092 * (0.75 + 0.5 * Noise(place * 0.6));

    return Tiles(abs(roof.y) > abs(roof.z) ? place.y : place.x, EAVE_HEIGHT + roof.x * length(float2(rise, CELL)));
}

// その場所から館まで、どれだけ離れているか（m）
float ClearanceAt(float2 place)
{
    float2 cell = floor((place - _FootprintArea.xy) / CELL);
    bool isOutside = _FootprintArea.z < 1.0 || cell.x < 0.0 || cell.y < 0.0 || cell.x >= _FootprintArea.z || cell.y >= _FootprintArea.w;
    return isOutside ? NOTHING : FootprintAt(cell).y;
}

// 石を積んだ壁の明るさ。1段ごとに、目地をずらす
float Masonry(float across, float h)
{
    float row = floor(h * 2.9);
    float2 stone = float2(across * 1.7 + frac(row * 0.5) + 0.3 * Hash(float2(row, 2.0)), h * 2.9);
    float2 from = abs(frac(stone) - 0.5);
    float joint = max(smoothstep(0.44, 0.49, from.x), smoothstep(0.38, 0.46, from.y));
    return lerp(0.014 + 0.017 * Hash(floor(stone)), 0.005, joint);
}

// 館の外壁の明るさ。acrossは壁に沿った場所（m）、yは高さ、sideは壁の向き（窓の値の中の位置）
float HouseWall(float4 cell, float across, float y, float side)
{
    float isUpper = step(STOREY, y);
    float h = y - STOREY * isUpper;
    float along = frac(across / CELL);
    // 2階は、黒い木の骨組みの間に漆喰を塗ってある
    float beam = min(min(h, STOREY - h) - 0.12, (0.5 - abs(along - 0.5)) * CELL - 0.07);
    float tone = isUpper < 0.5 ? Masonry(across, h) : beam < 0.0 ? 0.004 : 0.026 + 0.014 * Noise(float2(across * 1.3, h * 0.9));

    float sides = isUpper > 0.5 ? cell.w : cell.z;
    if (frac(floor(sides / exp2(side) + 0.01) * 0.5) > 0.25)
    {
        float2 pane = float2(abs(along - 0.5) * CELL, h);
        if (pane.x < 0.65 && pane.y > 0.75 && pane.y < 2.3) tone = 0.008;
        if (pane.x < 0.55 && pane.y > 0.85 && pane.y < 2.2) tone = pane.x < 0.025 || abs(pane.y - 1.6) < 0.025 ? 0.008 : 0.0012;
        // 窓の下の枠に積もった雪
        if (pane.x < 0.68 && abs(pane.y - 0.78) < 0.05) tone = 0.08;
    }
    // 吹きだまり
    float drift = GROUND_HEIGHT + 0.15 + 0.6 * Noise(float2(across * 0.8, side * 9.0));
    if (y < drift) tone = 0.085;
    return tone;
}

// 窓から見える、張り出した自分の館。xyzが色、wが視線に沿った距離（m）。見えなければNOTHING
float4 House(float3 position, float3 view, float3 inward)
{
    float4 none = float4(0.0, 0.0, 0.0, NOTHING);
    if (_FootprintArea.z < 1.0) return none;

    // 窓の板は壁の内側にあるので、壁の外へ出てから調べ始める
    float2 at = (position.xz - inward.xz * 0.2 - _FootprintArea.xy) / CELL;
    float2 cell = floor(at);
    float2 direction = float2(view.x < 0.0 ? -1.0 : 1.0, view.z < 0.0 ? -1.0 : 1.0);
    float2 perCell = CELL / max(abs(view.xz), 0.0001);
    float2 next = (direction * (cell - at) + max(direction, 0.0)) * perCell;
    float away = 0.0;
    float side = 0.0;

    // 視線が通るマスを、近い方から順に見ていく
    for (int i = 0; i < FOOTPRINT_STEPS; i++)
    {
        if (cell.x < 0.0 || cell.y < 0.0 || cell.x >= _FootprintArea.z || cell.y >= _FootprintArea.w) return none;

        float4 here = FootprintAt(cell);
        float leave = min(next.x, next.y);
        if (here.x > 0.5)
        {
            float top = STOREY * here.x + 0.15;
            float y = position.y + view.y * away;
            if (y < top)
            {
                float2 from = at * CELL + view.xz * away;
                float across = side < 1.5 ? from.y : from.x;
                float up = y - top + EAVE_HEIGHT;
                if (up < 0.0) return float4(SNOW_LIGHT * HouseWall(here, across, y, side) * (up > -0.25 ? 0.4 : 1.0), away);
                // 軒先の瓦と、その縁に積もった雪
                bool isSnow = up > EAVE_HEIGHT - 0.06 - 0.12 * Noise(float2(across * 2.0, 1.0));
                return float4(isSnow ? SNOW_LIGHT * 0.085 : Tiles(across, up), away);
            }
            // 傾いた屋根。少しずつ進んで、視線が屋根の下に入った所を探す
            float rise = here.x > 1.5 ? HIGH_ROOF_RISE : LOW_ROOF_RISE;
            float4 corners = float4(RoofCornerAt(cell), RoofCornerAt(cell + float2(1.0, 0.0)),
                RoofCornerAt(cell + float2(0.0, 1.0)), RoofCornerAt(cell + 1.0));
            float before = away;
            float gapBefore = y - top - RoofAt(corners, saturate(at + view.xz * away / CELL - cell)).x * rise;
            for (int j = 1; j <= ROOF_STEPS; j++)
            {
                float reach = lerp(away, leave, float(j) / float(ROOF_STEPS));
                float gap = position.y + view.y * reach - top - RoofAt(corners, saturate(at + view.xz * reach / CELL - cell)).x * rise;
                if (gap < 0.0)
                {
                    float hit = lerp(before, reach, saturate(gapBefore / max(gapBefore - gap, 0.0001)));
                    float2 inCell = saturate(at + view.xz * hit / CELL - cell);
                    return float4(RoofColor(RoofAt(corners, inCell), (cell + inCell) * CELL, rise), hit);
                }
                before = reach;
                gapBefore = gap;
            }
        }

        away = leave;
        if (next.x < next.y)
        {
            cell.x += direction.x;
            next.x += perCell.x;
            side = direction.x > 0.0 ? 0.0 : 1.0;
        }
        else
        {
            cell.y += direction.y;
            next.y += perCell.y;
            side = direction.y > 0.0 ? 2.0 : 3.0;
        }
    }
    return none;
}

// 同じ距離に並ぶ木。かたまって林になる所と、開けている所がある
// originは、at.xが0の所の場所。rightは、at.xが増える向き
float2 Forest(float2 at, float away, float spacing, float openness, float blur, float2 origin, float2 right)
{
    float index = floor(at.x / spacing);
    float2 result = 0.0;
    for (int i = -1; i <= 1; i++)
    {
        float id = index + float(i);
        float2 key = float2(id, away) + floor(_ScenerySeed * 7.0);
        float random = Hash(key);
        // 隣どうしが近い値になるむらで、林の切れ目を作る
        if (Noise(float2(id * 0.29, away * 1.7) + _ScenerySeed) < openness) continue;

        float x = (id + 0.5 + (Hash(key + 3.3) - 0.5) * 0.9) * spacing;
        float height = lerp(3.6, 10.5, pow(random, 1.4)) * (0.8 + 0.4 * Noise(float2(id * 0.4, away)));
        // 館の中や、枝が壁に刺さる所には立てない
        if (ClearanceAt(origin + right * x) < CELL * 0.7 + height * 0.25) continue;

        float2 tree = TreeSprite(float2(at.x - x, at.y - GroundAt(x, away) + 0.15), random, height, blur - log2(height * 0.2));
        result = float2(lerp(result.x, tree.x, tree.y), max(result.y, tree.y));
    }
    return result;
}

// 方角で決まる、遠くの山。xが明るさ、yが山か空か
float2 Mountain(float3 view)
{
    float2 uv = float2(atan2(view.x, view.z) / 6.2831853 + _ScenerySeed * 0.37, (view.y / length(view.xz) * 0.75 + 0.05) / 0.7);
    if (uv.y > 0.995) return 0.0;
    return tex2Dlod(_Mountains, float4(uv.x, max(uv.y, 0.03), 0.0, 0.0)).ra;
}

// 窓の1点から見える外の色
float3 Outside(float3 position, float3 view, float3 inward, float pixel, float time, float wind)
{
    float3 right = float3(-inward.z, 0.0, inward.x);
    float depth = max(-dot(view, inward), 0.03);
    // 1m奥へ進むごとに、横と上へずれる量
    float2 slope = float2(dot(view, right), view.y) / depth;
    // 向きの違う窓に、同じ林が見えないようにする
    float2 start = float2(dot(position, right) + dot(inward, float3(131.0, 0.0, 57.0)), position.y);

    // 突風で、見通しがゆっくり変わる。止んだ時だけ、遠くの山まで見える
    float gust = smoothstep(0.1, 0.9, Noise(float2(time * 0.22 * wind, 2.0)));
    float2 horizon = start + slope * 9.0;
    float haze = Noise(horizon * float2(0.16, 0.3) - float2(time * 0.9, -time * 0.25) * wind)
        * 0.6 + 0.4 * Noise(horizon * float2(0.45, 0.8) - float2(time * 2.1, -time * 0.5) * wind);
    float3 mist = float3(0.017, 0.022, 0.033) * (0.45 + 1.5 * haze * gust);

    float2 mountain = Mountain(view);
    float clear = saturate(1.3 - gust * 0.7 - haze * 0.5);
    // 空は、山より少しだけ明るい
    float3 color = lerp(mist * 1.3 + float3(0.012, 0.016, 0.024), mist * 0.35 + SNOW_LIGHT * mountain.x * mountain.x * 0.19, mountain.y * (0.3 + 0.7 * clear));

    // 張り出した自分の館があれば、その向こうの山と空を隠す
    float4 house = House(position, view, inward);
    float houseAway = house.w * depth;
    if (house.w < NOTHING)
    {
        float3 surface = position.y + view.y * house.w < GROUND_HEIGHT ? SNOW_LIGHT * 0.08 : house.xyz;
        color = lerp(mist, surface, exp(-houseAway * 0.03) * (1.0 - 0.6 * haze * gust * saturate(houseAway / 14.0)));
    }

    // 遠い方から順に、雪の丘と、その上の林を重ねる
    for (int j = 0; j < HILLS; j++)
    {
        float away = 46.0 * pow(0.56, float(j));
        if (away > houseAway) continue;

        float2 at = start + slope * away;
        // 遠いほど、舞う雪にまぎれる
        float seen = exp(-away * 0.022) * (1.0 - 0.5 * haze * gust);
        float ground = GroundAt(at.x, away);
        float blur = log2(max(pixel * away * TREE_PIXELS_PER_METER, 1.0));

        float bank = 0.75 + 0.5 * Noise(float2(at.x * 0.5, at.y * 2.0 + away));
        float3 snow = SNOW_LIGHT * 0.092 * bank * exp(-max(ground - at.y, 0.0) * 0.12);
        color = lerp(color, lerp(mist, snow, seen), smoothstep(0.0, 0.05 + 0.006 * away, ground - at.y));

        float2 tree = Forest(at, away, 1.5 + away * 0.035, j == HILLS - 1 ? 0.6 : 0.43, blur,
            -inward.xz * (away - dot(position, inward)) - right.xz * dot(inward, float3(131.0, 0.0, 57.0)), right.xz);
        float3 needles = SNOW_LIGHT * (0.0025 + 0.27 * tree.x * tree.x);
        color = lerp(color, lerp(mist, needles, seen), tree.y);
    }

    // すぐ外の地面。窓の近くだけが、ぼんやり明るい
    if (view.y < 0.0)
    {
        float reach = (GROUND_HEIGHT - position.y) / view.y * depth;
        float close = step(0.0, reach) * step(reach, houseAway) * (1.0 - smoothstep(1.5, 3.5, reach));
        color = lerp(color, SNOW_LIGHT * 0.115 * (0.8 + 0.4 * Noise(float2(start.x + slope.x * reach, reach) * 0.9)), close);
    }

    for (int i = 0; i < SNOW_LAYERS; i++)
    {
        float away = 0.3 * pow(1.5, float(i));
        if (away > houseAway) break;

        float2 at = start + slope * away;
        // 地面より下には降らない
        float above = smoothstep(GROUND_HEIGHT - 0.05, GROUND_HEIGHT + 0.3, at.y);
        float light = (0.3 * exp(-away * 0.32) + 0.018) * (0.55 + 0.45 * gust);
        color += float3(0.78, 0.88, 1.0) * Snow(at, away, float(i) + 1.0, time, wind) * light * above;
    }
    return color;
}

// ガラスに映る火。鏡と同じように、窓の向こうの反対側に火があるものとして描く
float3 Reflect(float3 outside, float3 position, float3 view, float3 inward, float3 eye, float4 flame)
{
    // 縁の方から曇って凍っている分だけ、ガラスは少し白い
    float3 color = outside + float3(0.004, 0.005, 0.007);
    if (flame.w <= 0.0) return color;

    float3 mirrored = flame.xyz - 2.0 * dot(flame.xyz - position, inward) * inward;
    float missed = length(cross(mirrored - eye, view));
    float nearness = 1.0 / (1.0 + 0.35 * dot(flame.xyz - position, flame.xyz - position));

    // 明るい所から暗い外は見えない
    color *= lerp(1.0, 0.07, flame.w * smoothstep(0.03, 0.22, nearness));
    float core = exp(-missed * missed * 1600.0);
    float glow = exp(-missed * 9.0);
    float room = 0.012 + 0.035 * exp(-missed * 1.6);
    float3 fire = float3(1.0, 0.72, 0.36) * core * 1.1 + float3(1.0, 0.42, 0.12) * (glow * 0.35 + room);
    return color + fire * flame.w * saturate(nearness * 2.2);
}

#endif
