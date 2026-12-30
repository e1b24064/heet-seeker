using HeatSeeker.Items;
using NUnit.Framework;
using UnityEngine;

namespace HeatSeeker.Tests.Items
{
    public sealed class InventoryTests
    {
        private Inventory _inventory;
        private ItemData _lighter;
        private ItemData _wood;
        private ItemData _key;
        private ItemData _can;

        [SetUp]
        public void SetUp()
        {
            _inventory = new Inventory();
            _lighter = ScriptableObject.CreateInstance<ItemData>();
            _wood = ScriptableObject.CreateInstance<ItemData>();
            _key = ScriptableObject.CreateInstance<ItemData>();
            _can = ScriptableObject.CreateInstance<ItemData>();
        }

        [Test]
        public void 手ぶらで拾うと選んでいる枠に入る()
        {
            _inventory.Select(1);
            _inventory.PickUp(_wood);

            Assert.That(_inventory.Selected == _wood, Is.True);
            Assert.That(_inventory[0] == null, Is.True);
        }

        [Test]
        public void 何か持っている時は空いている小さい番号の枠に入り_手の物は変わらない()
        {
            _inventory.PickUp(_lighter);
            _inventory.PickUp(_wood);

            Assert.That(_inventory.Selected == _lighter, Is.True);
            Assert.That(_inventory[1] == _wood, Is.True);
        }

        [Test]
        public void 満杯で拾うと手の物と入れ替わる()
        {
            Fill();
            _inventory.Select(1);

            ItemData released = _inventory.PickUp(_can);

            Assert.That(released == _wood, Is.True);
            Assert.That(_inventory.Selected == _can, Is.True);
            Assert.That(_inventory[0] == _lighter, Is.True);
            Assert.That(_inventory[2] == _key, Is.True);
        }

        [Test]
        public void 空きがある時は何も出てこない()
        {
            Assert.That(_inventory.PickUp(_lighter) == null, Is.True);
        }

        [Test]
        public void 使って空いた枠は詰めない()
        {
            Fill();
            _inventory.Select(1);
            _inventory.RemoveSelected();

            Assert.That(_inventory[0] == _lighter, Is.True);
            Assert.That(_inventory[1] == null, Is.True);
            Assert.That(_inventory[2] == _key, Is.True);
        }

        [Test]
        public void 空いた枠には次に拾った物が入る()
        {
            Fill();
            _inventory.Select(1);
            _inventory.RemoveSelected();
            _inventory.Select(0);
            _inventory.PickUp(_can);

            Assert.That(_inventory[1] == _can, Is.True);
            Assert.That(_inventory.Selected == _lighter, Is.True);
        }

        [Test]
        public void 手ぶらでなくそうとしても何も起きない()
        {
            Assert.That(_inventory.RemoveSelected() == null, Is.True);
        }

        [Test]
        public void 手の物が別の物に変わっても枠は変わらない()
        {
            Fill();
            _inventory.Select(2);
            _inventory.ReplaceSelected(_can);

            Assert.That(_inventory[2] == _can, Is.True);
            Assert.That(_inventory[1] == _wood, Is.True);
            Assert.That(_inventory.SelectedIndex, Is.EqualTo(2));
        }

        [Test]
        public void 端の枠から次を選ぶと反対の端に回る()
        {
            _inventory.Select(0);
            _inventory.SelectNext(-1);
            Assert.That(_inventory.SelectedIndex, Is.EqualTo(2));

            _inventory.SelectNext(1);
            Assert.That(_inventory.SelectedIndex, Is.EqualTo(0));
        }

        [Test]
        public void ホイールで持ち替えると空の枠を飛ばす()
        {
            Fill();
            _inventory.Select(1);
            _inventory.RemoveSelected();
            _inventory.Select(0);

            Assert.That(_inventory.TrySelectNextFilled(1), Is.True);
            Assert.That(_inventory.SelectedIndex, Is.EqualTo(2));
            Assert.That(_inventory.TrySelectNextFilled(-1), Is.True);
            Assert.That(_inventory.SelectedIndex, Is.EqualTo(0));
        }

        [Test]
        public void ほかに物がなければホイールで持ち替わらない()
        {
            _inventory.PickUp(_lighter);

            Assert.That(_inventory.TrySelectNextFilled(1), Is.False);
            Assert.That(_inventory.SelectedIndex, Is.EqualTo(0));
        }

        private void Fill()
        {
            _inventory.PickUp(_lighter);
            _inventory.PickUp(_wood);
            _inventory.PickUp(_key);
        }
    }
}
