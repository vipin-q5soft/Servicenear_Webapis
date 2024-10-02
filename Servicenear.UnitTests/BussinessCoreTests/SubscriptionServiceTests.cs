using System;
using Framework.SharedCore.FeatureFlag;
using Moq;
using Servicenear.BussinessCore.Implementations.SubscriptionModule;
using Servicenear.DataCore.IRepository.Subscription;
using Servicenear.ModelCore.Subscription;
using Xunit;

namespace Servicenear.UnitTests.BussinessCoreTests;

public class SubscriptionServiceTests
{

    private readonly ISubscriptionService _subscriptionService;
    private readonly Mock<IBranchSubscriptionRepository> _branchSubscriptionRepository;
    private readonly Mock<ISubscriptionMasterRepository> _subscriptionMasterRepository;
    private readonly Mock<IFeatureFlagManager> _featureFlagManager;

    public SubscriptionServiceTests()
    {
        // _mockSubscriptionService = new Mock<ISubscriptionService>();
        
        _branchSubscriptionRepository= new Mock<IBranchSubscriptionRepository>();
        _subscriptionMasterRepository= new Mock<ISubscriptionMasterRepository>();
        _featureFlagManager= new Mock<IFeatureFlagManager>();

        _subscriptionService = new SubscriptionService(_subscriptionMasterRepository.Object,
        _branchSubscriptionRepository.Object,_featureFlagManager.Object);

    }

    [Fact]
    public async Task CreateMonthlyUsage_ShouldCheckBranchSubscription_BeforeCreating()
    {
        // Arrange
        var branchId = 1;
        var activeSubscription = new List<BranchSubscriptionDto>{ new() {
            BranchId = branchId,
            BzId = 1,
        }};

        _branchSubscriptionRepository
            .Setup(x => x.GetBranchSubscriptionsByBranchIdAsync(branchId))
            .ReturnsAsync(activeSubscription);

        // Act
        var result = await _subscriptionService
                        .CreateMonthlySubscriptionForBranch(branchId,DateTime.Today,DateTime.Now.AddDays(30));
        // Assert
        _branchSubscriptionRepository.Verify(x => x.GetBranchSubscriptionsByBranchIdAsync(branchId), Times.Once);
        
    }

    [Fact]
    public async Task CreateMonthlyUsage_ShouldReturnFalse_WhenNoActiveSubscription()
    {
        // Arrange
        var branchId = 1;
        var activeSubscription = new List<BranchSubscriptionDto>{ new() {
            BranchId = branchId,
            BzId = 1,
        }};

        _branchSubscriptionRepository
            .Setup(x => x.GetBranchSubscriptionsByBranchIdAsync(branchId))
            .ReturnsAsync((List<BranchSubscriptionDto>)null);

        // Act
        var result = await _subscriptionService
                        .CreateMonthlySubscriptionForBranch(branchId,DateTime.Today,DateTime.Now.AddDays(30));
        
        // Assert
        _branchSubscriptionRepository.Verify(x => x.GetBranchSubscriptionsByBranchIdAsync(branchId), Times.Once);
        Xunit.Assert.False(result);
        
    }




}
