using GettingGym.Domain.TrainerAggregate;
using GettingGym.Domain.UnitTests.TestConstants;
namespace GettingGym.Domain.UnitTests.TestUtils.Trainers
{
    public static class TrainerFactory
    {
        public static Trainer CreateTrainer(
            Guid? userId = null,
            Guid? id = null)
        {
            return new Trainer(
                userId: userId ?? Constants.User.Id,
                id: id ?? Constants.Trainer.Id);
        }
    }
}
