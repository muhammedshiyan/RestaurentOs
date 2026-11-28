# RestaurantOS product images

The POS product cards now display local food photographs from `Assets/Products`.

- Images are bundled with the application and copied to the build output.
- Product-to-image selection is computed by `Product.ImagePath` in `Models/Entities.cs`.
- `ImagePath` is marked `[NotMapped]`, so this visual enhancement does not add a database column or require a migration.
- To replace a photo, keep the same filename and overwrite the JPG in `Assets/Products`.
- To add a new menu item photo, add a JPG and extend the `ImagePath` switch expression.

The included images are AI-generated illustrative catalogue photographs. Replace them with your restaurant's approved menu photography before commercial use if exact dish representation is required.
