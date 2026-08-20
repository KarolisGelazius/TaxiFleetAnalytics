using L3_LD_L18;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Linq;

namespace L3Tests
{
    [TestClass]
    public class LinkListTests
    {
        [TestMethod]
        public void GetEnumerator_EmptyList_ReturnsFalse()
        {
            var list = new LinkList<int>();

            var e = list.GetEnumerator();

            Assert.IsFalse(e.MoveNext());
        }

        [TestMethod]
        public void Append_ElementAdded_ContainsReturnsTrue()
        {
            var list = new LinkList<int>();

            list.Append(10);

            Assert.IsTrue(list.Contains(10));
        }

        [TestMethod]
        public void Contains_EmptyList_ReturnsFalse()
        {
            var list = new LinkList<int>();

            Assert.IsFalse(list.Contains(5));
        }

        [TestMethod]
        public void Contains_DifferentValue_ReturnsFalse()
        {
            var list = new LinkList<int>();

            list.Append(10);

            Assert.IsFalse(list.Contains(5));
        }

        [TestMethod]
        public void Append_MultipleElements_AllExist()
        {
            var list = new LinkList<int>();

            list.Append(1);
            list.Append(2);
            list.Append(3);

            Assert.IsTrue(list.Contains(1));
            Assert.IsTrue(list.Contains(2));
            Assert.IsTrue(list.Contains(3));
        }

        [TestMethod]
        public void GetEnumerator_ReturnsElementsInOrder()
        {
            var list = new LinkList<int>();

            list.Append(1);
            list.Append(2);

            var e = list.GetEnumerator();

            e.MoveNext();
            Assert.AreEqual(1, e.Current);

            e.MoveNext();
            Assert.AreEqual(2, e.Current);
        }

        [TestMethod]
        public void Sort_UnsortedList_SortsCorrectly()
        {
            var list = new LinkList<int>();

            list.Append(5);
            list.Append(1);
            list.Append(3);

            list.Sort();

            var arr = list.ToArray();

            Assert.AreEqual(1, arr[0]);
            Assert.AreEqual(3, arr[1]);
            Assert.AreEqual(5, arr[2]);
        }

        [TestMethod]
        public void Sort_AlreadySorted_RemainsSorted()
        {
            var list = new LinkList<int>();

            list.Append(1);
            list.Append(2);
            list.Append(3);

            list.Sort();

            var arr = list.ToArray();

            Assert.AreEqual(1, arr[0]);
            Assert.AreEqual(2, arr[1]);
            Assert.AreEqual(3, arr[2]);
        }

        [TestMethod]
        public void Sort_SingleElement_NoChange()
        {
            var list = new LinkList<int>();

            list.Append(10);

            list.Sort();

            var e = list.GetEnumerator();
            e.MoveNext();

            Assert.AreEqual(10, e.Current);
        }

        [TestMethod]
        public void Sort_EmptyList_NoCrash()
        {
            var list = new LinkList<int>();

            list.Sort();

            Assert.IsFalse(list.GetEnumerator().MoveNext());
        }
    }
}