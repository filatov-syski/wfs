using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Windows;
using System.Windows.Media;
using AquaFlowViz.Models;

namespace AquaFlowViz.ViewModels
{
    public class NodeVM : INotifyPropertyChanged
    {
        public Component Component { get; }
        public NodeVM(Component c) { Component = c; }
        private Point _pos;
        public Point Position { get => _pos; set { _pos = value; OnPropertyChanged(); } }
        public event PropertyChangedEventHandler? PropertyChanged;
        void OnPropertyChanged([CallerMemberName] string? n=null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
    }

    public class EdgeVM
    {
        public NodeVM From { get; }
        public NodeVM To { get; }
        public ConnectionKind Kind { get; }
        public EdgeVM(NodeVM f, NodeVM t, ConnectionKind k) { From=f; To=t; Kind=k; }
    }

    public class PlantVM : INotifyPropertyChanged
    {
        public ObservableCollection<NodeVM> Nodes { get; } = new();
        public ObservableCollection<EdgeVM> Edges { get; } = new();
        public PlantData Data { get; private set; } = new();
        private NodeVM? _selected;
        public NodeVM? Selected { get => _selected; set { _selected = value; OnPropertyChanged(); } }
        private double _scale = 1.0;
        public double Scale { get => _scale; set { _scale = Math.Clamp(value, 0.5, 2.5); OnPropertyChanged(); } }

        public event PropertyChangedEventHandler? PropertyChanged;
        void OnPropertyChanged([CallerMemberName] string? n=null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));

        public void Load()
        {
            try
            {
                var path = Path.Combine(AppContext.BaseDirectory, "Data", "plant.json");
                var json = File.ReadAllText(path);
                Data = JsonSerializer.Deserialize<PlantData>(json, new JsonSerializerOptions{PropertyNameCaseInsensitive=true}) ?? new PlantData();
                Build();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка загрузки данных", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        void Build()
        {
            Nodes.Clear(); Edges.Clear();
            var map = Data.Components.ToDictionary(c => c.Id, c => new NodeVM(c));
            foreach (var n in map.Values) Nodes.Add(n);
            foreach (var e in Data.Connections)
                if (map.TryGetValue(e.From, out var f) && map.TryGetValue(e.To, out var t))
                    Edges.Add(new EdgeVM(f, t, e.Kind));
            AutoLayout(map);
        }

        void AutoLayout(Dictionary<string, NodeVM> map)
        {
            var conns = Data.Connections;
            var starts = conns.Where(c=>c.Kind==ConnectionKind.Main).Select(c=>c.From).ToList();
            var targets = conns.Where(c=>c.Kind==ConnectionKind.Main).Select(c=>c.To).ToHashSet();
            var start = starts.FirstOrDefault(s=>!targets.Contains(s)) ?? "K1";

            List<string> order = new();
            var visited = new HashSet<string>();
            var current = start;

            while (true)
            {
                if (visited.Contains(current)) break;
                order.Add(current); visited.Add(current);
                var next = conns.FirstOrDefault(c=>c.From==current && c.Kind==ConnectionKind.Main)?.To;
                if (next is null || current=="NF") break;
                current = next;
            }
            var afterNF = conns.FirstOrDefault(c=>c.From=="NF" && c.Kind==ConnectionKind.Permeate)?.To;
            if (afterNF!=null)
            {
                current = afterNF;
                if (!visited.Contains(current)) { order.Add(current); visited.Add(current); }
                while (true)
                {
                    var next = conns.FirstOrDefault(c=>c.From==current && c.Kind==ConnectionKind.Main)?.To;
                    if (next is null || visited.Contains(next)) break;
                    order.Add(next); visited.Add(next);
                    current = next;
                    if (next=="DST") break;
                }
            }

            double xMain = 60, y0=60, yStep=120, xSide=440;
            for (int i=0;i<order.Count;i++)
                if (map.TryGetValue(order[i], out var n))
                    n.Position = new System.Windows.Point(xMain, y0 + i*yStep);

            foreach (var e in Edges)
            {
                if (e.Kind != ConnectionKind.Main)
                {
                    var idx = order.IndexOf(e.From.Component.Id);
                    var y = idx>=0 ? y0 + idx*yStep + (e.Kind==ConnectionKind.Concentrate ? 30 : 60) : y0;
                    e.To.Position = new System.Windows.Point(xSide, y);
                }
            }
        }
    }
}
