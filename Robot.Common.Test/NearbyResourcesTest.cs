using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;

namespace Robot.Common.Test
{
    [TestClass]
    public class NearbyResourcesTest
    {
        [TestMethod]
        public void GetNearbyResources_NoCyclicMap_ReturnsCorrectStations()
        {
            var pos = new Position(40, 40);
            int distance = 2;
            var stations = new List<EnergyStation>()
            {
                new EnergyStation() { Position = new Position(38, 40) }, // +
                new EnergyStation() { Position = new Position(42, 42) }, // +
                new EnergyStation() { Position = new Position(37, 40) }, // -
                new EnergyStation() { Position = new Position(40, 40) }  // +
            };

            var map = new Map() { Stations = stations, MaxPozition = new Position(100, 100) };

            List<EnergyStation> res = map.GetNearbyResources(pos, distance);

            Assert.AreEqual(3, res.Count);
            Assert.IsTrue(res.Contains(stations[0]));
            Assert.IsTrue(res.Contains(stations[1]));
            Assert.IsFalse(res.Contains(stations[2]));
            Assert.IsTrue(res.Contains(stations[3]));
        }

        [TestMethod]
        public void GetNearbyResources_CyclicMap_ReturnsCorrectStations()
        {
            var pos = new Position(0, 2);
            int distance = 3;
            var stations = new List<EnergyStation>()
            {
                new EnergyStation() { Position = new Position(2, 2)   }, // +
                new EnergyStation() { Position = new Position(0, 0)   }, // +
                new EnergyStation() { Position = new Position(0, 99)  }, // +
                new EnergyStation() { Position = new Position(99, 2)  }, // + 
                new EnergyStation() { Position = new Position(99, 99) }, // +
                new EnergyStation() { Position = new Position(90, 90) }, // -
                new EnergyStation() { Position = new Position(5, 5)   }  // -
            };

            var map = new Map() { Stations = stations, MaxPozition = new Position(100, 100) };

            List<EnergyStation> res = map.GetNearbyResources(pos, distance);

            Assert.AreEqual(5, res.Count);
            Assert.IsTrue(res.Contains(stations[0]));
            Assert.IsTrue(res.Contains(stations[1]));
            Assert.IsTrue(res.Contains(stations[2]));
            Assert.IsTrue(res.Contains(stations[3]));
            Assert.IsTrue(res.Contains(stations[4]));
            Assert.IsFalse(res.Contains(stations[5]));
            Assert.IsFalse(res.Contains(stations[6]));
        }
    }
}
