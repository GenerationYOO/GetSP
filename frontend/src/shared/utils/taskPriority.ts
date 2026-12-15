type TaskPriority = | "Обычная"
  | "Неотложная"
  | "Критическая"
  | "Серьезная"
  | "Незначительная";

const priorityMap: Record<TaskPriority, string> = {
  "Обычная": "Normal",
  "Неотложная": "Urgent",
  "Критическая": "Critical",
  "Серьезная": "Major",
  "Незначительная": "Minor"
};

const priorityRussianLabels: Record<string, TaskPriority> = {
  "Normal": "Обычная",
  "Urgent": "Неотложная",
  "Critical": "Критическая",
  "Major": "Серьезная",
  "Minor": "Незначительная",
};

const priorityLabels: Record<number, TaskPriority> = {
  0: "Обычная",
  1: "Неотложная",
  2: "Критическая",
  3: "Серьезная",
  4: "Незначительная",
};

const priorityValues: Record<TaskPriority, number> = {
  "Обычная": 0,
  "Неотложная": 1,
  "Критическая": 2,
  "Серьезная": 3,
  "Незначительная": 4,
};

export function getPriorityClassName(priority: string): string {
  return priorityMap[priority as TaskPriority] || "Unknown";
}

export function getPriorityLabel(priority: number): string {
  if (typeof priority === "number") {
    return priorityLabels[priority] ?? "Неизвестная";
  }
  if (typeof priority === "string") {
    return priorityRussianLabels[priority] ?? priority;
  }

  return "Неизвестная";
}
export function getPriorityValue(priority: string): number {
  return priorityValues[priority as TaskPriority] ?? -1;
}