/**
 * Shared Motion for Vue (motion-v) spring & easing tokens following Animate UI rules.
 * All movement stays strictly on GPU-composited properties (transform, opacity, filter).
 */

export const EASE_OUT = [0.23, 1, 0.32, 1] as const
export const EASE_SOFT = [0.215, 0.61, 0.355, 1] as const
export const EASE_LEAVE = [0, 0, 0.58, 1] as const

export const SPRING_PRESS = {
  type: 'spring' as const,
  stiffness: 550,
  damping: 30,
  restSpeed: 10
}

export const SPRING_CHOICE = {
  type: 'spring' as const,
  stiffness: 500,
  damping: 32
}

export const SPRING_SELECTION = {
  type: 'spring' as const,
  stiffness: 380,
  damping: 32
}

export const SPRING_POP = {
  type: 'spring' as const,
  stiffness: 380,
  damping: 28
}

export const SPRING_ENTRANCE = {
  type: 'spring' as const,
  stiffness: 210,
  damping: 26
}

export const SPRING_BAR = {
  type: 'spring' as const,
  stiffness: 180,
  damping: 24
}

export const PANEL_ENTER_TRANSITION = {
  duration: 0.28,
  ease: EASE_OUT
}

export const PANEL_EXIT_TRANSITION = {
  duration: 0.16,
  ease: EASE_LEAVE
}

export const IN_VIEW_ONCE = {
  once: true,
  amount: 0.15
} as const
