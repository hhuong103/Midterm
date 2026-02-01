using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Midterm.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Text;

namespace Midterm.ViewModels
{

    public partial class ClassroomEquipmentViewModel : ObservableObject
    {
        private readonly EquipmentStorage _storage = new();
        private bool _initialized;

        [ObservableProperty] private string newEquipmentName = "";
        [ObservableProperty] private string newQuantityText = "1";
        [ObservableProperty] private bool newIsAvailable = true;

        // Filter UI
        [ObservableProperty] private bool showMissingOnly = false;

        // ObservableCollection binding (List update)
        public ObservableCollection<EquipmentItem> Items { get; } = new();
        public ObservableCollection<EquipmentItem> DisplayItems { get; } = new();

        [ObservableProperty] private int totalCount;
        [ObservableProperty] private int availableCount;
        [ObservableProperty] private int missingCount;

        public ClassroomEquipmentViewModel()
        {
           
            Items.CollectionChanged += Items_CollectionChanged;


            RefreshDisplayItems();
            RefreshSummary();
        }

        public async Task InitializeAsync()
        {
            if (_initialized) return;
            _initialized = true;

            Items.Clear();

            var data = await _storage.LoadAsync();

            if (data.Count == 0)
            {
                data = new List<EquipmentItem>
        {
            new EquipmentItem { Name="Projector", Quantity=1, IsAvailable=true },
            new EquipmentItem { Name="Marker", Quantity=5, IsAvailable=true },
        };
                await _storage.SaveAsync(data);
            }

            foreach (var x in data) Items.Add(x);

            RefreshDisplayItems();
            UpdateSummary();
        }


        private void Items_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.NewItems != null)
                foreach (EquipmentItem it in e.NewItems) HookItem(it);

            if (e.OldItems != null)
                foreach (EquipmentItem it in e.OldItems) UnhookItem(it);

            RefreshDisplayItems();
            RefreshSummary();
        }

        private void HookItem(EquipmentItem it) => it.PropertyChanged += Item_PropertyChanged;
        private void UnhookItem(EquipmentItem it) => it.PropertyChanged -= Item_PropertyChanged;

        private void Item_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            // Nếu đổi IsAvailable mà đang filter “missing only” thì refresh list + summary
            RefreshDisplayItems();
            RefreshSummary();
        }

        partial void OnShowMissingOnlyChanged(bool value) => RefreshDisplayItems();

        private void RefreshDisplayItems()
        {
            DisplayItems.Clear();

            IEnumerable<EquipmentItem> src = Items;
            if (ShowMissingOnly)
                src = Items.Where(x => !x.IsAvailable);

            foreach (var it in src)
                DisplayItems.Add(it);
        }

        private void RefreshSummary()
        {
            TotalCount = Items.Count;
            AvailableCount = Items.Count(x => x.IsAvailable);
            MissingCount = Items.Count(x => !x.IsAvailable);
        }
        private void UpdateSummary() => RefreshSummary();


        // Command binding (Button actions)
        [RelayCommand]
        private async Task AddEquipment()
        {
            if (string.IsNullOrWhiteSpace(NewEquipmentName))
                return;

            if (!int.TryParse(NewQuantityText, out var parsedQuantity) || parsedQuantity <= 0)
                return;

            var item = new EquipmentItem
            {
                Name = NewEquipmentName.Trim(),
                Quantity = parsedQuantity,
                IsAvailable = NewIsAvailable
            };

            Items.Add(item);

            RefreshDisplayItems();
            UpdateSummary();

            await _storage.SaveAsync(Items);   // ✅ lưu ngay
        }


        [RelayCommand]
        private void ClearInput()
        {
            NewEquipmentName = "";
            NewQuantityText = "1";
            NewIsAvailable = true;
        }

        [RelayCommand]
        private async Task RemoveEquipment(EquipmentItem item)
        {
            if (item is null) return;

            Items.Remove(item);

            RefreshDisplayItems();
            UpdateSummary();

            await _storage.SaveAsync(Items);  
        }

    }
}