namespace BlaisePascal.Abstraction_Marco_Gasperoni.Domain
{
    public interface IAttacker
    {
        int Attack();

        string DescribeAttack();

        bool CanAttack { get; }
    }
}
