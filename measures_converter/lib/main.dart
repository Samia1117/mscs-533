// Flutter Measures Converter App
// Assignment 1 - MSCS-533
// This app lets users convert between different units of measurement
// Supports length units (meters, feet, miles, etc.) and weight units (kg, pounds, etc.)

import 'package:flutter/material.dart';

// entry point - just starts the app
void main() => runApp(const ConverterApp());

// this is the main app widget, sets up the theme and stuff
class ConverterApp extends StatelessWidget {
  const ConverterApp({super.key});

  @override
  Widget build(BuildContext context) {
    return MaterialApp(
      title: 'Measures Converter',
      theme: ThemeData(primarySwatch: Colors.blue),
      home: const ConverterPage(),
      debugShowCheckedModeBanner: false, // hides the debug banner in the corner
    );
  }
}

// the main page of the app - needs to be stateful because the UI changes when user converts
class ConverterPage extends StatefulWidget {
  const ConverterPage({super.key});

  @override
  State<ConverterPage> createState() => _ConverterPageState();
}

class _ConverterPageState extends State<ConverterPage> {
  // controller to read whatever the user typed in the text field
  final TextEditingController _valueController = TextEditingController();

  // start with meters -> feet as the default selection
  String _fromUnit = 'meters';
  String _toUnit = 'feet';
  String _result = ''; // this holds the output text shown at the bottom

  // list of all the units we support - both metric and imperial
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

  // keeping track of which units are length vs weight
  // this way we can show an error if someone tries to convert meters to pounds
  final Set<String> _lengthUnits = {
    'meters', 'kilometers', 'centimeters', 'feet', 'miles', 'inches', 'yards',
  };

  final Set<String> _weightUnits = {
    'kilograms', 'grams', 'pounds', 'ounces',
  };

  // converts any unit to the "base" unit for that category
  // for length the base is meters, for weight it's grams
  // that way I only need to know each conversion factor once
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

  // takes a value in the base unit and converts it to whatever unit we want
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

  // this runs when the user hits the Convert button
  void _convert() {
    // make sure the user actually typed a number
    final double? input = double.tryParse(_valueController.text);
    if (input == null) {
      setState(() => _result = 'Please enter a valid number.');
      return;
    }

    // check that both units are in the same category (can't mix length and weight)
    final bool bothLength = _lengthUnits.contains(_fromUnit) && _lengthUnits.contains(_toUnit);
    final bool bothWeight = _weightUnits.contains(_fromUnit) && _weightUnits.contains(_toUnit);
    if (!bothLength && !bothWeight) {
      setState(() => _result = 'Cannot convert between different unit types.');
      return;
    }

    // do the actual conversion: first go to base unit, then to the target unit
    final double base = _toBase(input, _fromUnit);
    final double result = _fromBase(base, _toUnit);

    // update the result text on screen
    setState(() {
      _result = '$input $_fromUnit are ${result.toStringAsFixed(3)} $_toUnit';
    });
  }

  // clean up the text controller when this widget is removed
  @override
  void dispose() {
    _valueController.dispose();
    super.dispose();
  }

  // builds the UI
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
            // label + text field for the number the user wants to convert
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

            // dropdown to pick the unit we're converting FROM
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

            // dropdown to pick the unit we're converting TO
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

            // the convert button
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

            // shows the result after conversion (or an error message)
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
