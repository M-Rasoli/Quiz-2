using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Quiz_2.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Quiz_2.Configurations
{
    public class CardConfiguration : IEntityTypeConfiguration<Card>
    {
        public void Configure(EntityTypeBuilder<Card> builder)
        {
            builder.HasKey(x => x.CardNumber);
            builder.HasData(new List<Card>()
                {
                    new Card() {CardNumber = "6219861911221122", HolderName = "Mohammad" ,Password = "123", Balance = 200,IsActive = true},
                    new Card() {CardNumber = "6219861933443344", HolderName = "Mahdi" ,Password = "123", Balance = 100,IsActive = true}
                });
        }
    }
}
