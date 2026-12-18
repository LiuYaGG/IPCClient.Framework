using IPC.Plc.Communication.Core;
using IPC.Plc.Communication.Infrastructure;
using static IPC.Plc.Communication.Core.PlcDataType;

namespace IPCClient;

internal sealed class DeviceFamily(string name, DeviceSession[] devices)
{
    internal string Name => name;
    internal DeviceSession[] Devices => devices;
}

internal static class DeviceCatalog
{
    // 只显示对应标签页支持的驱动。名称、参数、能力和地址示例来自通信库。
    private static readonly (string Name, string Ids)[] Groups =
    [
        ("虚拟 PLC", "builtin.virtual-plc"),
        ("西门子", "legacy.siemens-s7"),
        ("三菱", "legacy.mitsubishi-mc legacy.mitsubishi-mc-1e legacy.mitsubishi-serial legacy.mitsubishi-ql-serial"),
        ("Modbus", "builtin.modbus-tcp builtin.modbus-udp legacy.modbus-rtu legacy.modbus-ascii"),
        ("欧姆龙", "legacy.omron-fins"),
        ("罗克韦尔", "legacy.rockwell-cip legacy.rockwell-pccc legacy.ethernet-ip"),
        ("倍福", "legacy.beckhoff-ads"),
        ("国产 PLC", "native.inovance-easy native.xinje-internal native.wecon-lx6-identity native.delta-cip-registers native.fatek-facon native.vigor-vs"),
        ("其他 PLC", "native.keyence-kv native.panasonic-mewtocol native.panasonic-mewtocol-dat native.panasonic-fp7 native.fuji-sph native.ge-srtp native.ge-egd native.ls-xgt native.cimon-hmi native.toyopuc-computerlink native.yaskawa-memobus native.yokogawa-fam3"),
        ("机器人", "native.abb-rws1 native.abb-rws2 native.fanuc-hmi native.kuka-c3 native.kuka-ethernetkrl native.kuka-varproxy native.ur-rtde native.jaka-status native.dobot-dashboard native.dobot-feedback native.dobot-feedback-v3 native.yaskawa-hses"),
        ("工业互联", "legacy.opc-ua legacy.opc-da legacy.mqtt-southbound legacy.bacnet-ip legacy.snmp legacy.canopen"),
        ("仪表与驱动", "builtin.dlt645-2007 builtin.cjt188-2004 builtin.cjt188-2018 native.azbil-cpl native.rkc-com-me2 native.invt-gd350-explicit native.invt-gd350-input"),
        ("生产设备", "native.mtconnect native.atlas-openprotocol equipment.secs-gem equipment.ipc-cfx equipment.hermes-supervisory equipment.scpi-socket")
    ];

    internal static DeviceFamily[] Load()
    {
        var drivers = PlcDriverPluginRegistry.GetRegisteredDrivers()
            .ToDictionary(x => x.DriverId, StringComparer.OrdinalIgnoreCase);
        return Groups.Select(group => new DeviceFamily(group.Name,
            group.Ids.Split(' ').Where(drivers.ContainsKey).Select(id => new DeviceSession(drivers[id])).ToArray()))
            .Where(group => group.Devices.Length > 0).ToArray();
    }

    internal static string Title(PlcDriverPluginInfo driver) => driver.DriverId switch
    {
        "builtin.virtual-plc" => "Virtual PLC · 本机模拟",
        "legacy.mitsubishi-mc" => "Mitsubishi MC 3E / 4E",
        "legacy.rockwell-cip" => "Rockwell CIP / Logix",
        "native.keyence-kv" => "基恩士 · KV Host Link",
        "native.inovance-easy" => "汇川 · Easy Ethernet",
        "native.xinje-internal" => "信捷 · XD/XL Internal",
        "native.wecon-lx6-identity" => "维控 · CIP Identity",
        "native.delta-cip-registers" => "台达 · AH/AS CIP",
        "native.fatek-facon" => "永宏 · FACON",
        "native.vigor-vs" => "丰炜 · VS Computer Link",
        "native.panasonic-fp7" => "松下 · FP7 MEWTOCOL7 (只读)",
        "native.panasonic-mewtocol" => "松下 · MEWTOCOL-COM",
        "native.panasonic-mewtocol-dat" => "松下 · MEWTOCOL-DAT",
        _ => driver.DisplayName.Replace("Built-in ", "")
    };

    private static readonly PlcDataType[] Ordered =
    [
        Bool, PlcDataType.Byte, UInt8, Int8, PlcDataType.Int16, PlcDataType.UInt16, PlcDataType.Int32, PlcDataType.UInt32, PlcDataType.Int64, PlcDataType.UInt64, Float, PlcDataType.Double, PlcDataType.String,
        BoolArray, ByteArray, UInt8Array, Int8Array, Int16Array, UInt16Array, Int32Array, UInt32Array,
        Int64Array, UInt64Array, FloatArray, DoubleArray, Coil, CoilArray, DiscreteInput, DiscreteInputArray
    ];

    internal static PlcDataType[] Types(PlcDriverPluginInfo driver)
    {
        if (driver.TagAddressExamples.Count != 0)
            return [.. Ordered.Where(driver.TagAddressExamples.ContainsKey)];
        var p = driver.Protocol;
        if (p == "VirtualPlc") return Ordered;
        bool modbus = p.StartsWith("Modbus");
        bool cip = p is "RockwellCip" or "EtherNetIp" or "BeckhoffAds" or "CanOpen";
        bool meter = p is "Dlt6452007" or "Cjt1882004" or "Cjt1882018";
        bool arrays = cip || modbus || p.StartsWith("Mitsubishi") ||
                      p is "OmronFins" or "OpcDa" or "OpcUa" or "SiemensS7" or "MqttClient";
        return [.. Ordered.Where(type => type switch
        {
            Coil or CoilArray or DiscreteInput or DiscreteInputArray => modbus,
            PlcDataType.Byte or ByteArray => p is "SiemensS7" or "RockwellCip" or "EtherNetIp" or "BeckhoffAds" or "OpcUa",
            UInt8Array => cip || p is "SiemensS7" or "OpcUa" or "MqttClient",
            UInt8 => cip || p is "SiemensS7" or "OpcUa" or "MqttClient" or "Snmp",
            Int8 => cip || p is "Snmp" or "MqttClient",
            Int8Array => cip,
            PlcDataType.Int64 or PlcDataType.UInt64 => arrays || p is "BacnetIp" or "Snmp",
            Bool => !meter,
            PlcDataType.Double => p != "RockwellPccc",
            _ => arrays || !type.ToString().EndsWith("Array")
        })];
    }

    internal static string Example(PlcDriverPluginInfo driver, PlcDataType type)
    {
        if (driver.TagAddressExamples.TryGetValue(type, out var sample)) return sample;
        bool bit = type is Bool or BoolArray;
        return driver.Protocol switch
        {
            "SiemensS7" => type switch
            {
                Bool or BoolArray => "DB1.DBX0.0",
                PlcDataType.Byte or ByteArray or UInt8 or UInt8Array or PlcDataType.String => "DB1.DBB0",
                PlcDataType.Int16 or PlcDataType.UInt16 or Int16Array or UInt16Array => "DB1.DBW0",
                _ => "DB1.DBD0"
            },
            "RockwellCip" => "Program:MainProgram.Speed",
            "RockwellPccc" => type == PlcDataType.String ? "ST9:0" : bit ? "B3:0/1" : "N7:0",
            "EtherNetIp" => "@0x01/1/7",
            "OmronFins" => bit ? "CIO100.00" : "D100",
            "BeckhoffAds" => "MAIN.Counter",
            "OpcDa" => "Random.Int4",
            "OpcUa" => "ns=2;s=Channel.Device.Tag",
            "MqttClient" => "line1/speed",
            "Snmp" => "1.3.6.1.2.1.1.3.0",
            "CanOpen" => "1:0x6041:0",
            "BacnetIp" => bit ? "binaryInput:1" : "analogInput:1",
            "Dlt6452007" => "DLT645:000000000001:00010000",
            "Cjt1882004" or "Cjt1882018" => "CJ188:12345678901234:901F",
            "ModbusTcp" or "ModbusUdp" or "ModbusRtu" or "ModbusAscii" => type switch
            {
                Coil or CoilArray => "00001",
                DiscreteInput or DiscreteInputArray => "10001",
                _ => "40001"
            },
            _ => bit ? "M0" : "D0"
        };
    }
}
