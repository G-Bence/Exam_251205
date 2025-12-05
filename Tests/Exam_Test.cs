using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_251205.Tests
{
    [TestFixture]
    internal class Exam_Test
    {
        Exam DasExam;
        List<int> newList;

        [SetUp]
        public void SetUp()
        {
            DasExam = new Exam();
            newList = new List<int>() { 5, 15, -1, -1, 39, 56, 50, 60, 61, 70, 71, 80, 89, 99, 75, 81, 102 };
            //DasExam.Ponts = newList;*/
        }

        [Test]
        public void TestAddPoint()
        {
            DasExam.AddPoint(15);
            Assert.That(DasExam.ponts, Is.EqualTo(new List<int>() { 15 }));

            Assert.Throws<ArgumentException>(() =>
            {
                DasExam.AddPoint(-5);
            });

            Assert.Throws<ArgumentException>(() =>
            {
                DasExam.AddPoint(101);
            });
        }

        [Test]
        public void TestIsEveryone()
        {
            Assert.That(DasExam.IsEveryone(), Is.EqualTo(false));

            DasExam.ponts = newList;
            Assert.That(DasExam.IsEveryone(), Is.EqualTo(true));
        }

        [Test]
        public void TestFail()
        {
            Assert.That(DasExam.Fail(), Is.EqualTo(0));

            DasExam.ponts = newList;
            Assert.That(DasExam.Fail(), Is.EqualTo(5));
        }

        [Test]
        public void TestNarrowPass()
        {
            Assert.That(DasExam.NarrowPass(), Is.EqualTo(0));

            DasExam.ponts = newList;
            Assert.That(DasExam.NarrowPass(), Is.EqualTo(3));
        }

        [Test]
        public void TestMedium()
        {
            Assert.That(DasExam.Medium(), Is.EqualTo(0));

            DasExam.ponts = newList;
            Assert.That(DasExam.Medium(), Is.EqualTo(2));
        }

        [Test]
        public void TestGood()
        {
            Assert.That(DasExam.Good(), Is.EqualTo(0));

            DasExam.ponts = newList;
            Assert.That(DasExam.Good(), Is.EqualTo(3));
        }


        [Test]
        public void TestExpceptional()
        {
            Assert.That(DasExam.Expceptional(), Is.EqualTo(0));

            DasExam.ponts = newList;
            Assert.That(DasExam.Expceptional(), Is.EqualTo(4));
        }

        
        [Test]
        public void TestSus()
        {
            DasExam.ponts = newList;
            Assert.That(DasExam.Sus(4), Is.EqualTo(false));

            Assert.That(DasExam.Sus(2), Is.EqualTo(true));

            Assert.That(DasExam.Sus(110), Is.EqualTo(false));

            Assert.Throws<ArgumentException>(() =>
            {
                DasExam.Sus(-5);
            });
        }


        [Test]
        public void TestInvalidExams()
        {
            DasExam.ponts = newList;
            Assert.That(DasExam.InvalidExams(), Is.EqualTo(false));

            DasExam.ponts = new List<int>() { -1, -1, -1};
            Assert.That(DasExam.InvalidExams(), Is.EqualTo(true));

            DasExam.ponts = new List<int>() { -1, -1, -1, 99, 101, 85};
            Assert.That(DasExam.InvalidExams(), Is.EqualTo(true));

            DasExam.ponts = new List<int>() { -1, -1, -1, 101, 85 };
            Assert.That(DasExam.InvalidExams(), Is.EqualTo(true));

            DasExam.ponts = new List<int>() { -1, -1, 101, 85, 99};
            Assert.That(DasExam.InvalidExams(), Is.EqualTo(false));
        }
    }
}
