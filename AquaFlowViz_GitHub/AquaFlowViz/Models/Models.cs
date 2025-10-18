using System.Text.Json.Serialization;

namespace AquaFlowViz.Models
{
    public enum ComponentType
    {
        Valve, CheckValve, Strainer, Cartridge, Pump, Dosing,
        Nanofiltration, Mineralizer, UV, Tank, ServicePump, Distribution, Drain, Junction
    }

    public class Component
    {
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public ComponentType Type { get; set; }
        public string Details { get; set; } = "";
        public bool HasDrain { get; set; }
        public string? Service { get; set; }
        public string? Notes { get; set; }
    }

    public enum ConnectionKind { Main, Permeate, Concentrate, Drain }

    public class Connection
    {
        public string From { get; set; } = "";
        public string To { get; set; } = "";
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public ConnectionKind Kind { get; set; }
    }

    public class PlantData
    {
        public List<Component> Components { get; set; } = new();
        public List<Connection> Connections { get; set; } = new();
    }
}
