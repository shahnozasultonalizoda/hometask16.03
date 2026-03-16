using Domain;
using Infrastructure;

var grServive = new GroupService();

var group = new Group()
{
    Id = 1,
    Name = "JavaScript",
    Description = "This is javascript group"
};

var group2 = new Group()
{
    Id = 2,
    Name = "C#",
    Description = "This is C# group"
};


grServive.CreateGroup(group);
grServive.CreateGroup(group2);
grServive.DeleteGroup(1);

grServive.UpdateGroup(2,"html", "This is Html group");

foreach (var item in grServive.GetGroups())
{
    System.Console.WriteLine($"{item.Id} {item.Name} {item.Description}");
}