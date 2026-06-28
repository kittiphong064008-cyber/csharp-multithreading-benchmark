# csharp-multithreading-benchmark

โปรเจกต์นี้เป็นตัวอย่างสำหรับศึกษาการทำงานของ **Multithreading** ในภาษา C# โดยเน้นการวัดประสิทธิภาพของการประมวลผลแบบหลายเธรด (Multithreading Benchmark) ผ่านงานที่ใช้ทรัพยากรของ CPU อย่างหนัก (CPU-bound Task)

โปรแกรมเริ่มต้นจากเมธอด `Main()` ซึ่งทำหน้าที่สร้าง Thread จำนวน 5 ตัว (สามารถปรับเพิ่มหรือลดได้ตามต้องการ) โดยแต่ละ Thread จะถูกกำหนดให้ทำงานในเมธอด `HeavyWork()` พร้อมกัน เมื่อเรียก `new Thread(HeavyWork).Start();` ระบบปฏิบัติการจะสร้าง Thread ใหม่และนำไปเข้าสู่สถานะพร้อมทำงาน (Ready State) จากนั้น Scheduler ของระบบปฏิบัติการจะเป็นผู้จัดสรรให้แต่ละ Thread เข้าใช้ CPU ตามจำนวน Core ที่มีอยู่

ภายในเมธอด `HeavyWork()` โปรแกรมจะเริ่มจับเวลาด้วยคลาส `Stopwatch` เพื่อวัดระยะเวลาที่ใช้ในการประมวลผลของแต่ละ Thread จากนั้นจะสร้างตัวแปร `sum` สำหรับเก็บผลรวม และทำการวนลูปตั้งแต่ `0` จนถึง `uint.MaxValue` (4,294,967,295) พร้อมนำค่าของตัวแปร `i` มาบวกสะสมในทุก ๆ รอบของลูป การคำนวณนี้ถูกออกแบบให้เป็นงานที่ใช้ CPU อย่างหนัก (CPU-bound) โดยไม่มีการเข้าถึงไฟล์ ฐานข้อมูล หรือเครือข่าย เพื่อให้สามารถวัดประสิทธิภาพของ CPU ได้โดยตรง

เมื่อ Thread แต่ละตัวคำนวณเสร็จ จะหยุดการจับเวลาและแสดงผลผ่าน Console โดยรายงานหมายเลข Thread (`ManagedThreadId`) และเวลาที่ใช้ในการประมวลผล (`ElapsedMilliseconds`) ทำให้สามารถเปรียบเทียบระยะเวลาของแต่ละ Thread ได้อย่างชัดเจน

เนื่องจาก Thread ทุกตัวได้รับงานที่เหมือนกันทุกประการ และถูกสร้างขึ้นในช่วงเวลาใกล้เคียงกัน หากเครื่องคอมพิวเตอร์มีจำนวน Core เพียงพอ ระบบปฏิบัติการจะกระจาย Thread ไปทำงานบนหลาย Core พร้อมกัน ส่งผลให้ Thread ส่วนใหญ่เสร็จสิ้นในเวลาใกล้เคียงกัน อย่างไรก็ตาม เวลาที่แสดงอาจแตกต่างกันเล็กน้อย เนื่องจากการจัดสรรเวลาของ Scheduler การสลับบริบทของ Thread (Context Switching) และภาระงานอื่น ๆ ที่กำลังทำงานอยู่ในระบบ

หากจำนวน Thread มีมากกว่าจำนวน Core ของ CPU ระบบจะไม่สามารถประมวลผลทุก Thread พร้อมกันได้ แต่จะใช้เทคนิค Time Slicing หรือ Context Switching ในการสลับให้แต่ละ Thread เข้าใช้งาน CPU อย่างรวดเร็ว ซึ่งอาจทำให้เวลาการประมวลผลเพิ่มขึ้นและประสิทธิภาพลดลงเมื่อมี Thread จำนวนมากเกินความจำเป็น

โปรเจกต์นี้เหมาะสำหรับผู้ที่ต้องการศึกษาการทำงานของ Thread ในภาษา C# การจัดสรรงานของระบบปฏิบัติการ การใช้ทรัพยากรของ CPU แบบหลาย Core และผลกระทบของจำนวน Thread ต่อประสิทธิภาพของโปรแกรม โดยสามารถนำไปต่อยอดเพื่อเปรียบเทียบกับการใช้ `Task`, `ThreadPool` หรือ `Parallel.For` ใน .NET ได้ในอนาคต

This project demonstrates the fundamentals of **multithreading in C#** by creating multiple threads to execute a CPU-intensive workload simultaneously. The primary objective is to benchmark CPU performance, observe thread scheduling behavior, and understand how the operating system utilizes multiple CPU cores.

The program begins execution in the `Main()` method, where five independent threads are created using `new Thread(HeavyWork).Start();`. The number of threads can be adjusted depending on the experiment. Once started, each thread enters the operating system's scheduler, which assigns it to an available CPU core whenever possible.

Each thread executes the `HeavyWork()` method. At the beginning of the method, a `Stopwatch` object is created to measure the execution time. The thread then performs a computationally intensive task by iterating from `0` to `uint.MaxValue` (4,294,967,295) while continuously accumulating the loop counter into a variable named `sum`. Since the workload consists entirely of mathematical calculations without any file, database, or network operations, it represents a typical **CPU-bound task**.

After completing the calculation, the stopwatch is stopped, and the program prints the thread's managed ID together with its execution time in milliseconds. This allows the execution time of each thread to be compared directly.

Because every thread performs exactly the same amount of work and they are created almost simultaneously, systems with sufficient CPU cores will execute most threads in parallel. As a result, they typically finish at nearly the same time. Minor differences in execution time are expected due to operating system scheduling, context switching, and background processes competing for CPU resources.

If the number of threads exceeds the number of available CPU cores, true parallel execution is no longer possible for all threads simultaneously. Instead, the operating system performs **time slicing** through **context switching**, rapidly switching between threads to share CPU time. Excessive thread creation can therefore introduce scheduling overhead and reduce overall performance.

This project serves as a simple benchmark for studying thread creation, CPU utilization, operating system scheduling, and multicore processing in C#. It also provides a solid foundation for future comparisons with higher-level concurrency mechanisms such as `Task`, `ThreadPool`, and `Parallel.For` in the .NET platform.
