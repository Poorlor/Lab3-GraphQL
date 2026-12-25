using GraphQL.DataAccess.Entity;

namespace GraphQL.DataAccess.Data
{
    public class Subscription
    {
        [Subscribe]
        [Topic("TicketChanged")]
        public TicketChange OnTicketChanged([EventMessage] TicketChange change)
        {
            return change;
        }
    }
}
