using System.Collections.ObjectModel;
using System.Windows.Input;
using GroceryList.Application.Services;
using GroceryList.Domain.Entities;
using GroceryList.Wpf.Commands;

namespace GroceryList.Wpf.ViewModels;

public sealed class MainViewModel : BaseViewModel
{
    private readonly IGroceryService _groceryService;

    private string _newItemName = string.Empty;
    private int _newItemQuantity = 1;
    private string _errorMessage = string.Empty;
    private bool _isBusy;

    public MainViewModel(IGroceryService groceryService)
    {
        _groceryService = groceryService;
        Items = new ObservableCollection<GroceryItemViewModel>();
        AddItemCommand = new AsyncRelayCommand(AddItemAsync, CanAddItem);
    }

    public ObservableCollection<GroceryItemViewModel> Items { get; }

    public string NewItemName
    {
        get => _newItemName;
        set
        {
            if (SetProperty(ref _newItemName, value))
            {
                (AddItemCommand as AsyncRelayCommand)?.NotifyCanExecuteChanged();
            }
        }
    }

    public int NewItemQuantity
    {
        get => _newItemQuantity;
        set
        {
            if (SetProperty(ref _newItemQuantity, value))
            {
                (AddItemCommand as AsyncRelayCommand)?.NotifyCanExecuteChanged();
            }
        }
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        private set => SetProperty(ref _errorMessage, value);
    }

    public bool IsBusy
    {
        get => _isBusy;
        private set
        {
            if (SetProperty(ref _isBusy, value))
            {
                (AddItemCommand as AsyncRelayCommand)?.NotifyCanExecuteChanged();
            }
        }
    }

    public ICommand AddItemCommand { get; }

    public Task InitializeAsync()
    {
        return ExecuteWithHandlingAsync(async () =>
        {
            var items = await _groceryService.GetItemsAsync();
            UpdateItems(items);
        });
    }

    private bool CanAddItem()
    {
        return !IsBusy && !string.IsNullOrWhiteSpace(NewItemName) && NewItemQuantity >= 1;
    }

    private Task AddItemAsync()
    {
        return ExecuteWithHandlingAsync(async () =>
        {
            var items = await _groceryService.AddItemAsync(NewItemName, NewItemQuantity);
            UpdateItems(items);
            NewItemName = string.Empty;
            NewItemQuantity = 1;
        });
    }

    private Task IncreaseQuantityAsync(Guid id)
    {
        return ExecuteWithHandlingAsync(async () =>
        {
            var items = await _groceryService.IncreaseQuantityAsync(id);
            UpdateItems(items);
        });
    }

    private Task DecreaseQuantityAsync(Guid id)
    {
        return ExecuteWithHandlingAsync(async () =>
        {
            var items = await _groceryService.DecreaseQuantityAsync(id);
            UpdateItems(items);
        });
    }

    private Task DeleteItemAsync(Guid id)
    {
        return ExecuteWithHandlingAsync(async () =>
        {
            var items = await _groceryService.DeleteItemAsync(id);
            UpdateItems(items);
        });
    }

    private async Task ExecuteWithHandlingAsync(Func<Task> operation)
    {
        try
        {
            IsBusy = true;
            ErrorMessage = string.Empty;
            await operation();
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void UpdateItems(IEnumerable<GroceryItem> items)
    {
        Items.Clear();

        foreach (var item in items.OrderBy(item => item.Name))
        {
            Items.Add(new GroceryItemViewModel(
                item.Id,
                item.Name,
                item.Quantity,
                IncreaseQuantityAsync,
                DecreaseQuantityAsync,
                DeleteItemAsync));
        }
    }
}
