// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
export class ConfigError extends Error {}

export function nonEmpty(value: string | undefined): string | undefined {
  return value === undefined || value === "" ? undefined : value;
}
