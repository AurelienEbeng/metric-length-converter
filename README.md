# Functional Requirements
## Application Initialization
- The system shall initialize all text boxes with default values on form load.
- The system shall set appropriate text boxes to read-only by default on form load.

## Metric to US Length Conversion (Meters)
- The user shall be able to enter a metric length value in meters.
- The system shall convert the entered meter value to:
    - centimeters
    - US yards
- The system shall display the calculated centimeter and yard values in read-only text boxes.
- The system shall move the cursor focus to the next metric input field.
- The system shall perform conversions using methods from the MetricLength business class.

## Metric to US Length Conversion (Kilometers)
- The user shall be able to enter a metric length value in kilometers.
- The system shall convert the entered kilometer value to:
    - meters
    - US miles
- The system shall display the calculated meter and mile values in read-only text boxes.
- The system shall move the cursor focus to the next metric input field.
- The system shall perform conversions using methods from the MetricLength business class.

## Business Logic and Class Usage
- The system shall store all entered values in private fields of the MetricLength class.
- The system shall access stored values using public properties or constructors.
- The system shall calculate conversion results using public methods of the MetricLength class.
- The system shall implement conversion methods such as M_Yd() and Km_Mile().
- The system shall provide overloaded versions of conversion methods (with and without parameters).
- The system shall test and use both overloaded methods.

## Error Handling and Validation
- The system shall validate user input to ensure numeric values are entered.
- The system shall handle invalid or non-numeric input using try-catch.
- When invalid input is detected, the system shall:
    - Display an error message using a MessageBox
    - Place the cursor focus in the appropriate textbox

## Reset Functionality
- The user shall be able to reset the form.
- The system shall restore all text boxes to their default values.
- The system shall restore all text boxes to their default read-only states.

## Exit Functionality
- The user shall be able to exit the application using the Exit button.
- The system shall display a confirmation MessageBox with an interrogation icon.
- If the user clicks OK, the system shall close the application.
- If the user clicks Cancel, the system shall reset all values and properties to their default states.

## Output and Formatting
- The system shall format and display conversion results according to the provided example image.
- The system shall display message boxes consistent with the provided samples (Exit confirmation and NaN error).

  Checkout the demo on [LinkedIn](https://www.linkedin.com/feed/update/urn:li:activity:7414306510262140928/)
