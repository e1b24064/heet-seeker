namespace HeatSeeker.Mansion
{
    /// <summary>内装の素材。素材の一覧も、この番号順に並べる。</summary>
    public enum InteriorSurface
    {
        /// <summary>木の腰板と、深緑の壁紙。廊下と、人を迎える部屋</summary>
        GreenWall,
        /// <summary>低い腰板と、色あせたえんじの壁紙。寝室のまわり</summary>
        RoseWall,
        /// <summary>白いタイルと、むき出しの漆喰。水回り</summary>
        TiledWall,
        WoodFloor,
        TiledFloor,
        Carpet,
        Ceiling,
        /// <summary>扉の枠と、天井の梁</summary>
        Trim,
    }
}
