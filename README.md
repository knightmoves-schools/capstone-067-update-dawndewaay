# Backend Task App - Update

## The Internet: HTTP & HTML
[![The Internet: HTTP & HTML](https://img.youtube.com/vi/kBXQZMmiA4s/0.jpg)](https://www.youtube.com/watch?v=kBXQZMmiA4s)

```
Given that a `task` exists
When I click the `Edit` link on that `task`
Then the task `description` and `status` should populate the `Task` form
```

```
Given that an existing `task` is populated on the `Task` form
When I update the `description`
And I click the `Update` button
Then the task is updated with the new `description`
```

```
Given that an existing `task` is populated on the `Task` form
When I update the `status`
And I click the `Update` button
Then the task is moved to the new `status` column
```

Steps:
- in the `TaskRepository.cs` in the `FindById` method return the `task` that matches the `id` parameter
- in the `FindById` method if no `task` matches the `id` parameter then return `null` 
- in the `Update` method find the `task` that matches the `id` parameter
- in the `Update` method update the found `task` with the `status` and `description` parameter values
- in the `Update` method return the found `task`
- in the `Update` method if no `task` matches the `id` parameter then return `null`

Copyright &copy; 2023 Knight Moves. All Rights Reserved.

