using Domain;
using Domain.Cards;
using Xunit;

namespace UnitTests.Domain;

public class QACardTests
{
    [Fact]
    public void Rejects_missing_technical_or_hr_tag()
    {
        var ex = Assert.Throws<DomainValidationException>(() =>
            new QACard(Guid.NewGuid(), Guid.NewGuid(), "Tell me about yourself.", "Model answer.", null, null, DateTimeOffset.UtcNow));

        Assert.Equal("card.missing_tag", ex.Code);
    }

    [Fact]
    public void Accepts_a_technical_or_hr_tag()
    {
        var card = new QACard(Guid.NewGuid(), Guid.NewGuid(), "Tell me about yourself.", "Model answer.", QATag.Hr, null, DateTimeOffset.UtcNow);

        Assert.Equal(QATag.Hr, card.Tag);
    }
}
