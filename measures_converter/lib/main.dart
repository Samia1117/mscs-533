// Measures Converter App
// MSCS-533 Assignment - Flutter conversion app using Dart
// Converts between metric and imperial units for length and weight

import 'package:flutter/material.dart';

void main() => runApp(const ConverterApp());

// Root widget - sets up the app theme and home page
class ConverterApp extends StatelessWidget {
  const ConverterApp({super.key});

  @override
  Widget build(BuildContext context) {
    return MaterialApp(
      title: 'Measures Converter',
      theme: ThemeData(primarySwatch: Colors.blue),
      home: const ConverterPage(),
      debugShowCheckedModeBanner: false,
    );
  }
}

// Stateful widget to hold the converter UI and logic
class ConverterPage extends StatefulWidget {
  const ConverterPage({super.key});

  @override
  State<ConverterPage> createState() => _ConverterPageState();
}

class _ConverterPageState extends State<ConverterPage> {
  final TextEditingController _valueController = TextEditingController();

  // Default units shown on load
  String _fromUnit = 'meters';
  String _toUnit = 'feet';
  String _result = '';

  // All supported units - length (metric + imperial) and weight (metric + imperial)
  final List<String> _units = [
    'meters',
    'kilometers',
    'centimeters',
    'feet',
    'miles',
    'inches',
    'yards',
    'kilograms',
    'grams',
    'pounds',
    'ounces',
  ];

  // Length units set - used to validate same-category conversion
  final Set<String> _lengthUnits = {
    'meters', 'kilometers', 'centimeters', 'feet', 'miles', 'inches', 'yards',
  };

  // Weight units set - used to validate same-category conversion
  final Set<String> _weightUnits = {
    'kilograms', 'grams', 'pounds', 'ounces',
  };

  // Convert input value to the base unit for its category
  // Base unit for length = meters, base unit for weight = grams
  double _toBase(double value, String unit) {
    switch (unit) {
      case 'meters':      return value;
      case 'kilometers':  return value * 1000;
      case 'centimeters': return value * 0.01;
      case 'feet':        return value * 0.3048;
      case 'miles':       return value * 1609.344;
      case 'inches':      return value * 0.0254;
      case 'yards':       return value * 0.9144;
      case 'grams':       return value;
      case 'kilograms':   return value * 1000;
      case 'pounds':      return value * 453.592;
      case 'ounces':      return value * 28.3495;
      default:            return value;
    }
  }

  // Convert from the base unit to the target unit
  double _fromBase(double base, String unit) {
    switch (unit) {
      case 'meters':      return base;
      case 'kilometers':  return base / 1000;
      case 'centimeters': return base / 0.01;
      case 'feet':        return base / 0.3048;
      case 'miles':       return base / 1609.344;
      case 'inches':      return base / 0.0254;
      case 'yards':       return base / 0.9144;
      case 'grams':       return base;
      case 'kilograms':   return base / 1000;
      case 'pounds':      return base / 453.592;
      case 'ounces':      return base / 28.3495;
      default:            return base;
    }
  }

  // Main conversion handler - validates input then performs conversion
  void _convert() {
    final double? input = double.tryParse(_valueController.text);

    // Validate that the user entered a number
    if (input == null) {
      setState(() => _result = 'Please enter a valid number.');
      return;
    }

    // Prevent cross-category conversions (e.g. meters to pounds)
    final bool bothLength = _lengthUnits.contains(_fromUnit) && _lengthUnits.contains(_toUnit);
    final bool bothWeight = _weightUnits.contains(_fromUnit) && _weightUnits.contains(_toUnit);
    if (!bothLength && !bothWeight) {
      setState(() => _result = 'Cannot convert between different unit types.');
      return;
    }

    // Two-step conversion: input -> base unit -> target unit
    final double base   = _toBase(input, _fromUnit);
    final double result = _fromBase(base, _toUnit);

    setState(() {
      _result = '$input $_fromUnit are ${result.toStringAsFixed(3)} $_toUnit';
    });
  }

  @override
  void dispose() {
    _valueController.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Text(
          'Measures Converter',
          style: TextStyle(color: Colors.white, fontWeight: FontWeight.bold),
        ),
        centerTitle: true,
        backgroundColor: Colors.blue,
      ),
      body: Padding(
        padding: const EdgeInsets.all(20.0),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.center,
          children: [
            // Input field for the numeric value to convert
            const Text('Value', style: TextStyle(fontSize: 18, color: Colors.grey)),
            TextField(
              controller: _valueController,
              keyboardType: const TextInputType.numberWithOptions(decimal: true),
              style: const TextStyle(color: Colors.blue, fontSize: 18),
              decoration: const InputDecoration(
                enabledBorder: UnderlineInputBorder(
                  borderSide: BorderSide(color: Colors.blue),
                ),
                focusedBorder: UnderlineInputBorder(
                  borderSide: BorderSide(color: Colors.blue, width: 2),
                ),
              ),
            ),

            const SizedBox(height: 20),

            // Dropdown for the source unit
            const Text('From', style: TextStyle(fontSize: 18, color: Colors.grey)),
            DropdownButton<String>(
              value: _fromUnit,
              isExpanded: true,
              style: const TextStyle(color: Colors.blue, fontSize: 18),
              underline: Container(height: 1, color: Colors.grey),
              items: _units
                  .map((u) => DropdownMenuItem(value: u, child: Text(u)))
                  .toList(),
              onChanged: (val) => setState(() => _fromUnit = val!),
            ),

            const SizedBox(height: 20),

            // Dropdown for the target unit
            const Text('To', style: TextStyle(fontSize: 18, color: Colors.grey)),
            DropdownButton<String>(
              value: _toUnit,
              isExpanded: true,
              style: const TextStyle(color: Colors.blue, fontSize: 18),
              underline: Container(height: 1, color: Colors.grey),
              items: _units
                  .map((u) => DropdownMenuItem(value: u, child: Text(u)))
                  .toList(),
              onChanged: (val) => setState(() => _toUnit = val!),
            ),

            const SizedBox(height: 30),

            // Convert button triggers the conversion logic
            ElevatedButton(
              onPressed: _convert,
              style: ElevatedButton.styleFrom(
                backgroundColor: Colors.grey[300],
                foregroundColor: Colors.blue,
                padding: const EdgeInsets.symmetric(horizontal: 30, vertical: 12),
              ),
              child: const Text('Convert', style: TextStyle(fontSize: 16)),
            ),

            const SizedBox(height: 30),

            // Displays the conversion result
            Text(
              _result,
              style: const TextStyle(fontSize: 18, color: Colors.black87),
              textAlign: TextAlign.center,
            ),
          ],
        ),
      ),
    );
  }
}
