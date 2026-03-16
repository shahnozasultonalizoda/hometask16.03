
using Domain;

namespace Infrastructure;

public class GroupService
{
    private List<Group> groups = [];
    public List<Group> GetGroups()
    {
        return groups;
    }

    public void CreateGroup(Group group)
    {
        groups.Add(group);
    }

    public void UpdateGroup(int id , string name , string desc)
    {
        foreach(var item in groups)
        {
            if(item.Id == id)
            {
                item.Name = name;
                item.Description = desc;
            }
        }
    }

    public void DeleteGroup(int id)
    {
        groups.RemoveAll(x => x.Id == id);
    }


}
