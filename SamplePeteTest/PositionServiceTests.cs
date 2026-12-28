using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SamplePeteService;
using SamplePeteService.EntityModels;

namespace SamplePeteTest
{
    [TestClass]
    public class PositionServiceTests
    {
        private static LutPosition _lutPosition;
        private static Context _dbContext;
        private static PositionService _positionService;

        [ClassInitialize()]
        public static void InitTestSuite(TestContext testContext)
        {
            _lutPosition = new()
            {
                Position = "Some Position"
            };
        }

        [TestInitialize]
        public void Setup()
        {
            _dbContext = new();
            _positionService = new(_dbContext);
        }

        [TestCleanup]
        public void Cleanup()
        {
            _dbContext.Database.EnsureDeleted(); // Remove from memory
            _dbContext.Dispose();
        }

        [TestMethod]
        public async Task CreatePosition_RecordAdded()
        {
            // arrange

            // act
            await _positionService.CreatePositionAsync(_lutPosition).ConfigureAwait(false);

            // assert
            List<LutPosition> lstLutPosition = await _positionService.GetPositionsAsync().ConfigureAwait(false);
            Assert.IsNotNull(lstLutPosition[0]);
        }

        [TestMethod]
        public async Task GetPositions_ReturnsList()
        {
            // arrange

            // act
            List<LutPosition> lstLutPosition = await _positionService.GetPositionsAsync().ConfigureAwait(false);

            // assert
            Assert.IsNotNull(lstLutPosition);
        }

        [TestMethod]
        public async Task UpdatePosition_RecordUpdated()
        {
            // arrange
            await _positionService.CreatePositionAsync(_lutPosition).ConfigureAwait(false);
            List<LutPosition> lstLutPosition = await _positionService.GetPositionsAsync().ConfigureAwait(false);
            LutPosition lutPosition = lstLutPosition[0];
            lutPosition.Position = "Special Position";

            // act
            await _positionService.UpdatePositionAsync(lutPosition).ConfigureAwait(false);

            // assert
            lstLutPosition = await _positionService.GetPositionsAsync().ConfigureAwait(false);
            Assert.AreEqual(0, string.Compare(lstLutPosition[0].Position, "Special Position"));
        }

        [TestMethod]
        public async Task DeletePosition_RecordRemoved()
        {
            // arrange
            await _positionService.CreatePositionAsync(_lutPosition).ConfigureAwait(false);
            List<LutPosition> lstLutPosition = await _positionService.GetPositionsAsync().ConfigureAwait(false);
            LutPosition lutPosition = lstLutPosition[0];

            // act
            await _positionService.DeletePositionAsync(lutPosition).ConfigureAwait(false);

            // assert
            lstLutPosition = await _positionService.GetPositionsAsync().ConfigureAwait(false);
            Assert.IsEmpty(lstLutPosition);
        }
    }
}
