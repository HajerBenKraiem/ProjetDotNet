namespace tp2.Models.Help
{
    public class ListeCart
    {
        public List<Item> Items { get; private set; }
        public static readonly ListeCart Instance;

        static ListeCart()
        {
            Instance = new ListeCart();
            Instance.Items = new List<Item>();
        }

        protected ListeCart() { }

        // ✅ Ajout d’un produit au panier
        public void AddItem(Product prod)
        {
            if (prod == null)
                throw new ArgumentNullException(nameof(prod), "Le produit ne peut pas être null");

            if (Items == null)
                Items = new List<Item>();

            bool isFound = false;

            foreach (Item a in Items)
            {
                // ✅ Vérifie que a.Prod n’est pas null
                if (a.Prod != null && a.Prod.ProductId == prod.ProductId)
                {
                    a.quantite++;
                    isFound = true;
                    break;
                }
            }

            if (!isFound)
            {
                Item newItem = new Item(prod);
                newItem.quantite = 1;
                Items.Add(newItem);
            }
        }

        public void setToNUll()
        {
            Items?.Clear();
        }

        public void SetLessOneItem(Product prod)
        {
            if (prod == null) return;

            foreach (Item a in Items)
            {
                if (a.Prod != null && a.Prod.ProductId == prod.ProductId)
                {
                    if (a.quantite <= 1)
                    {
                        RemoveItem(a.Prod);
                    }
                    else
                    {
                        a.quantite--;
                    }
                    return;
                }
            }
        }

        public void SetItemQuantity(Product prod, int quantity)
        {
            if (prod == null) return;

            if (quantity <= 0)
            {
                RemoveItem(prod);
                return;
            }

            foreach (Item a in Items)
            {
                if (a.Prod != null && a.Prod.ProductId == prod.ProductId)
                {
                    a.quantite = quantity;
                    return;
                }
            }
        }

        public void RemoveItem(Product prod)
        {
            if (prod == null || Items == null) return;

            Item itemToRemove = Items.FirstOrDefault(a => a.Prod != null && a.Prod.ProductId == prod.ProductId);

            if (itemToRemove != null)
                Items.Remove(itemToRemove);
        }

        // ✅ Changer float → decimal pour cohérence
        public decimal GetSubTotal()
        {
            if (Items == null) return 0;

            decimal subTotal = 0;
            foreach (Item i in Items)
                if (i.Prod != null)
                    subTotal += i.TotalPrice;

            return subTotal;
        }
    }
}
