# Check potential bug in 4.0.0-pre.154-dev

## Summary

Overall the behaviors are expected and the parallel performance with or without collection fixture are fast.

However, the visualstudio runner has a little problem in displaying duration.

## Visual Studio Runner 4.0.0-pre.5

In short, the parallel runnings are working, but the displayed durations are incorrect at some levels.

![Packages](./TestExplorer.png)

In a group/class with 2 test cases, one takes 3 seconds and the other 5 seconds, they are actually running in parallel, taking totally 5 seconds as being measured by a stop watch. 

However, the runner for the test class reports total duration 8 seconds, and this is incorrect. And for the assembly level (TestProject1), is 16 seconds. and this is incorrect too.

In contrast, the summary for all the tests is giving 5.6 seconds, and this is correct. 

## Console Runner 4.0.0-pre.154
Working and displaying are working correctly as expected.

```
Running tests from TestProject1\bin\Release\net10.0\TestProject1.dll (net10.0|x64)
Running tests from TestProject2\bin\Release\net10.0\TestProject2.dll (net10.0|x64)
TestProject2\bin\Release\net10.0\TestProject2.dll (net10.0|x64) passed (5s 854ms)
TestProject1\bin\Release\net10.0\TestProject1.dll (net10.0|x64) passed (6s 069ms)

Test run summary: Passed!
  TestProject1\bin\Release\net10.0\TestProject1.dll (net10.0|x64) passed (6s 069ms)
  TestProject2\bin\Release\net10.0\TestProject2.dll (net10.0|x64) passed (5s 854ms)

  total: 6
  failed: 0
  succeeded: 6
  skipped: 0
  duration: 7s 427ms
  ```

## Catches

### testconfig.json
```json
{
	"xUnit": {
		"parallelizeTestCollections": true
	}
}
```

This stops the test cases from running parallel. Literally this does not make sense. I have verified this in 3 different solutions.

### SLN or SLNX

I have some solutions still stay with sln. Somehow this has stopped the test assemblies from running in parallel. Migrating to slnx resolves the problem.

