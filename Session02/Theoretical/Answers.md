### Q - Class vs Struct

**a) What is the difference between a class and a struct?**

- **Class:** A reference type. Assignment copies the reference, supports inheritance, and can be null.
- **Struct:** A value type. Assignment copies the actual value, does not support class inheritance, and cannot be null by default.

**b) Why are classes more suitable than structs for large applications?**

Classes support inheritance, polymorphism, and reference sharing, making them more suitable for complex objects, shared state, and building scalable and maintainable applications. Structs are better suited for small, simple data structures.