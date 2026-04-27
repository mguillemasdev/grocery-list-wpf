using System.Windows.Input;
using GroceryList.Wpf.Commands;

namespace GroceryList.Wpf.ViewModels;

public sealed class GroceryItemViewModel : BaseViewModel
{
    private int _quantity;

    public GroceryItemViewModel(Guid id, string name, int quantity, Func<Guid, Task> onIncrease, Func<Guid, Task> onDecrease, Func<Guid, Task> onDelete)
    {
        Id = id;
        Name = name;
        _quantity = quantity;

        IncreaseCommand = new AsyncRelayCommand(() => onIncrease(Id));
        DecreaseCommand = new AsyncRelayCommand(() => onDecrease(Id));
        DeleteCommand = new AsyncRelayCommand(() => onDelete(Id));
    }

    public Guid Id { get; }
    public string Name { get; }

    public int Quantity
    {
        get => _quantity;
        set => SetProperty(ref _quantity, value);
    }

    public ICommand IncreaseCommand { get; }
    public ICommand DecreaseCommand { get; }
    public ICommand DeleteCommand { get; }
}
