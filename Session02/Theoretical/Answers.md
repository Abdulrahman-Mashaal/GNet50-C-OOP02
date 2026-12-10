### Q01 - Class vs Struct

**a) What is the difference between a class and a struct?**

- **Class:** A reference type. Assignment copies the reference, supports inheritance, and can be null.
- **Struct:** A value type. Assignment copies the actual value, does not support class inheritance, and cannot be null by default.

**b) Why are classes more suitable than structs for large applications?**

Classes support inheritance, polymorphism, and reference sharing, making them more suitable for complex objects, shared state, and building scalable and maintainable applications. Structs are better suited for small, simple data structures.


### Q02 - Inheritance

**a) Which class is the parent class?**

`Shipment` is the parent (base) class.

**b) Which class is the child class?**

`ExpressShipment` is the child (derived) class because it inherits from `Shipment`.

**c) What members are inherited by ExpressShipment?**

`ExpressShipment` inherits the public `TrackingCode` property from `Shipment`.

**d) Why is inheritance better than duplicating the same code in multiple classes?**

Inheritance promotes code reusability, reduces code duplication, and makes applications easier to maintain and extend.