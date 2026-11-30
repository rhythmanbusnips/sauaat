// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
import { defineComponent, h, type Component } from 'vue'
import { useCapabilities } from '@/composables/useCapabilities'

export const withCapability = (capability: string, piece: Component) =>
  defineComponent({
    inheritAttrs: false,
    setup(_, { attrs }) {
      const has = useCapabilities()
      return () => (has(capability) ? h(piece, attrs) : null)
    },
  })
