# Burger Ordering with C# Windows Forms

An event-driven Windows desktop app turns burger, meal and ingredient choices into dated order rows. The UI is built with C# Windows Forms on .NET Framework 4.7.2.

## Application previews

![Burger ordering menu with a neutral image in the food photo area](docs/previews/menu-form-placeholder.png)

![Empty order grid showing the customer, meal, quantity and price columns](docs/previews/order-grid.png)

## Features

Choose a burger type and flavor, select a meal or sandwich, check ingredients, and enter quantity and customer details. The form adjusts available choices, can clear the current order and provides an image-save command for the displayed picture.

## How an order is priced

For a Beef / Grill Harley meal, `Form1` selects a unit price of 6.75 JD. Two meals give a total of 13.50 JD before display formatting. Required fields and selections must be present, and the phone and quantity must parse as integers. The primary form accepts whole quantities of one or more. A valid order appends the customer, timestamp, selections and price to the grid. The handler named “Print Order” writes a row and shows a confirmation.

![Order entry with integer parsing, positive quantity validation and order-grid insertion](docs/diagrams/order-validation.svg)

[Editable model · Order entry with integer parsing, positive quantity validation and order-grid insertion](docs/diagrams/order-validation.dot)

## Build and use

This source edition omits the three instructor-supplied photographs. Building the unchanged project requires locally supplied images named `1.jpg`, `2.jpg` and `3.jpg` at the project root.

On Windows, install the Visual Studio .NET desktop workload with the .NET Framework 4.7.2 targeting pack. Open [BurgerShopApp.sln](BurgerShopApp.sln), select BurgerShopApp as the startup project, select Debug, and use Build Solution followed by Ctrl+F5. For the photo controls, set the debugger working directory to `$(ProjectDir)` so `1.jpg`, `2.jpg` and `3.jpg` resolve. Enter fictional customer details, choose an item and inspect the grid.

## Implementation

The [event handlers and pricing rules](Form1.cs) and [generated form layout](Form1.Designer.cs) are two partial definitions of the same form.

## Verification and limitations

Both variants previously built and opened. In the primary form, blank, nonnumeric, negative and zero quantities were rejected. One meal recorded 6.75 JD and two recorded 13.5 JD. Navigation, clearing the inputs and saving and reopening the displayed picture passed. The archived variant retains its earlier behavior. The course instructor supplied the three food photographs as materials for this university programming assignment.

## Author

Maa'n Harahsheh.

## License

The [MIT License](LICENSE) covers the author's application logic in `Form1.cs` and `Program.cs`. The grant applies to original code authored by Maa'n Harahsheh. Third-party libraries, images, artwork, audio and other externally supplied materials retain their own terms.
