using Xunit;
using ContactBook;

namespace ContactBook.Tests;

public class ContactTests
{
    [Fact]
    public void Constructor_DefaultValues_ShouldCreateEmptyContact()
    {
        Contact contact = new Contact();

        Assert.Equal("", contact.GetFname());
        Assert.Equal("", contact.GetLname());
        Assert.Equal("", contact.GetPhone());
        Assert.Equal("", contact.GetEmail());
    }

    [Fact]
    public void Constructor_WithValues_ShouldSetAllFields()
    {
        Contact contact = new Contact(
            "Miguel",
            "Monsalve",
            "787-123-4567",
            "miguel@example.com"
        );

        Assert.Equal("Miguel", contact.GetFname());
        Assert.Equal("Monsalve", contact.GetLname());
        Assert.Equal("787-123-4567", contact.GetPhone());
        Assert.Equal("miguel@example.com", contact.GetEmail());
    }

    [Fact]
    public void SetFname_ShouldUpdateFirstName()
    {
        Contact contact = new Contact();

        contact.SetFname("Carlos");

        Assert.Equal("Carlos", contact.GetFname());
    }

    [Fact]
    public void SetLname_ShouldUpdateLastName()
    {
        Contact contact = new Contact();

        contact.SetLname("Rivera");

        Assert.Equal("Rivera", contact.GetLname());
    }

    [Fact]
    public void SetPhone_ShouldUpdatePhone()
    {
        Contact contact = new Contact();

        contact.SetPhone("939-555-2222");

        Assert.Equal("939-555-2222", contact.GetPhone());
    }

    [Fact]
    public void SetEmail_ShouldUpdateEmail()
    {
        Contact contact = new Contact();

        contact.SetEmail("test@example.com");

        Assert.Equal("test@example.com", contact.GetEmail());
    }

    [Fact]
    public void ToString_ShouldReturnExpectedFormat()
    {
        Contact contact = new Contact(
            "Miguel",
            "Monsalve",
            "787-123-4567",
            "miguel@example.com"
        );

        string result = contact.ToString();

        Assert.Equal(
            "Contact: [fname= Miguel, lname= Monsalve, phone= 787-123-4567, email= miguel@example.com]",
            result
        );
    }

    [Fact]
    public void Equals_WithSameValues_ShouldReturnTrue()
    {
        Contact contact1 = new Contact("Miguel", "Monsalve", "787", "miguel@example.com");
        Contact contact2 = new Contact("Miguel", "Monsalve", "787", "miguel@example.com");

        Assert.True(contact1.Equals(contact2));
    }

    [Fact]
    public void Equals_WithDifferentFirstName_ShouldReturnFalse()
    {
        Contact contact1 = new Contact("Miguel", "Monsalve", "787", "miguel@example.com");
        Contact contact2 = new Contact("Carlos", "Monsalve", "787", "miguel@example.com");

        Assert.False(contact1.Equals(contact2));
    }

    [Fact]
    public void Equals_WithDifferentLastName_ShouldReturnFalse()
    {
        Contact contact1 = new Contact("Miguel", "Monsalve", "787", "miguel@example.com");
        Contact contact2 = new Contact("Miguel", "Rivera", "787", "miguel@example.com");

        Assert.False(contact1.Equals(contact2));
    }

    [Fact]
    public void Equals_WithDifferentPhone_ShouldReturnFalse()
    {
        Contact contact1 = new Contact("Miguel", "Monsalve", "787", "miguel@example.com");
        Contact contact2 = new Contact("Miguel", "Monsalve", "939", "miguel@example.com");

        Assert.False(contact1.Equals(contact2));
    }

    [Fact]
    public void Equals_WithDifferentEmail_ShouldReturnFalse()
    {
        Contact contact1 = new Contact("Miguel", "Monsalve", "787", "miguel@example.com");
        Contact contact2 = new Contact("Miguel", "Monsalve", "787", "other@example.com");

        Assert.False(contact1.Equals(contact2));
    }

    [Fact]
    public void Equals_WithNullContact_ShouldReturnFalse()
    {
        Contact contact = new Contact("Miguel", "Monsalve", "787", "miguel@example.com");

        Assert.False(contact.Equals(null));
    }

    [Fact]
    public void Equals_WithSameReference_ShouldReturnTrue()
    {
        Contact contact = new Contact("Miguel", "Monsalve", "787", "miguel@example.com");

        Assert.True(contact.Equals(contact));
    }

    [Fact]
    public void EqualsObject_WithSameValues_ShouldReturnTrue()
    {
        Contact contact1 = new Contact("Miguel", "Monsalve", "787", "miguel@example.com");
        object contact2 = new Contact("Miguel", "Monsalve", "787", "miguel@example.com");

        Assert.True(contact1.Equals(contact2));
    }

    [Fact]
    public void EqualsObject_WithDifferentObjectType_ShouldReturnFalse()
    {
        Contact contact = new Contact("Miguel", "Monsalve", "787", "miguel@example.com");

        Assert.False(contact.Equals("Not a contact"));
    }

    [Fact]
    public void EqualityOperator_WithSameValues_ShouldReturnTrue()
    {
        Contact contact1 = new Contact("Miguel", "Monsalve", "787", "miguel@example.com");
        Contact contact2 = new Contact("Miguel", "Monsalve", "787", "miguel@example.com");

        Assert.True(contact1 == contact2);
    }

    [Fact]
    public void EqualityOperator_WithDifferentValues_ShouldReturnFalse()
    {
        Contact contact1 = new Contact("Miguel", "Monsalve", "787", "miguel@example.com");
        Contact contact2 = new Contact("Carlos", "Rivera", "939", "carlos@example.com");

        Assert.False(contact1 == contact2);
    }

    [Fact]
    public void EqualityOperator_BothNull_ShouldReturnTrue()
    {
        Contact? contact1 = null;
        Contact? contact2 = null;

        Assert.True(contact1 == contact2);
    }

    [Fact]
    public void EqualityOperator_LeftNull_ShouldReturnFalse()
    {
        Contact? contact1 = null;
        Contact contact2 = new Contact();

        Assert.False(contact1 == contact2);
    }

    [Fact]
    public void EqualityOperator_RightNull_ShouldReturnFalse()
    {
        Contact contact1 = new Contact();
        Contact? contact2 = null;

        Assert.False(contact1 == contact2);
    }

    [Fact]
    public void InequalityOperator_WithDifferentValues_ShouldReturnTrue()
    {
        Contact contact1 = new Contact("Miguel", "Monsalve", "787", "miguel@example.com");
        Contact contact2 = new Contact("Carlos", "Rivera", "939", "carlos@example.com");

        Assert.True(contact1 != contact2);
    }

    [Fact]
    public void InequalityOperator_WithSameValues_ShouldReturnFalse()
    {
        Contact contact1 = new Contact("Miguel", "Monsalve", "787", "miguel@example.com");
        Contact contact2 = new Contact("Miguel", "Monsalve", "787", "miguel@example.com");

        Assert.False(contact1 != contact2);
    }

    [Fact]
    public void GetHashCode_WithSameValues_ShouldBeEqual()
    {
        Contact contact1 = new Contact("Miguel", "Monsalve", "787", "miguel@example.com");
        Contact contact2 = new Contact("Miguel", "Monsalve", "787", "miguel@example.com");

        Assert.Equal(contact1.GetHashCode(), contact2.GetHashCode());
    }

    [Fact]
    public void GetHashCode_WithDifferentValues_ShouldUsuallyBeDifferent()
    {
        Contact contact1 = new Contact("Miguel", "Monsalve", "787", "miguel@example.com");
        Contact contact2 = new Contact("Carlos", "Rivera", "939", "carlos@example.com");

        Assert.NotEqual(contact1.GetHashCode(), contact2.GetHashCode());
    }

    [Fact]
    public void Contact_AfterUpdatingFields_ShouldReflectNewValues()
    {
        Contact contact = new Contact("Old", "Name", "000", "old@example.com");

        contact.SetFname("New");
        contact.SetLname("Person");
        contact.SetPhone("111");
        contact.SetEmail("new@example.com");

        Assert.Equal("New", contact.GetFname());
        Assert.Equal("Person", contact.GetLname());
        Assert.Equal("111", contact.GetPhone());
        Assert.Equal("new@example.com", contact.GetEmail());
    }

    [Fact]
    public void Contact_AfterUpdatingFields_ShouldEqualContactWithSameUpdatedValues()
    {
        Contact contact1 = new Contact("Old", "Name", "000", "old@example.com");

        contact1.SetFname("Miguel");
        contact1.SetLname("Monsalve");
        contact1.SetPhone("787");
        contact1.SetEmail("miguel@example.com");

        Contact contact2 = new Contact("Miguel", "Monsalve", "787", "miguel@example.com");

        Assert.Equal(contact1, contact2);
    }
}