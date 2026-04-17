using BlazingPizza.Models;

namespace BlazingPizza.Services;

public class OrderState
{
    public bool ShowingConfigureDialog { get; set; }
    public Pizza ConfiguringPizza { get; set; }
    public Order Order {get; private set;} = new Order();

    public void ShowConfigurePizzaDialog(PizzaSpecial special)
    {
        ConfiguringPizza = new Pizza()
        {
            Special = special,
            SpecialId = special.Id,
            Size = Pizza.DefaultSize,
            Toppings = new List<PizzaTopping>(),
        };

        ShowingConfigureDialog = true;
    }

    public void CancelConfigurePizzaDialog()
    {
        ConfiguringPizza = null;
        ShowingConfigureDialog = false;
    }

    public void ConfirmConfigurePizzaDialog()
    {
        if (!Order.Pizzas.Contains(ConfiguringPizza))
            Order.Pizzas.Add(ConfiguringPizza);

        ConfiguringPizza = null;
        ShowingConfigureDialog = false;
    }

    public void RemoveConfiguredPizza(Pizza pizza)
    {
        Order.Pizzas.Remove(pizza);
    }

    public void EditConfiguredPizza(Pizza pizza, int index)
    {
        ConfiguringPizza = pizza;
        ShowingConfigureDialog = true;
    }

    public void ResetOrder()
    {
        Order = new Order();
    }
}