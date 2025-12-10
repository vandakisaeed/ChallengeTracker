declare module '@hookform/resolvers/zod' {
  import { Resolver } from 'react-hook-form'
  export function zodResolver(schema: any): Resolver<any>
}
