import { afterEach, describe, expect, it, vi } from "vitest"
import { cleanup, fireEvent, render, screen } from "@testing-library/react"

import { VoiceVolumeSliderField } from "./VoiceVolumeSliderField/VoiceVolumeSliderField"

afterEach(() => {
  cleanup()
  vi.restoreAllMocks()
})

describe("VoiceVolumeSliderField", () => {
  it("renders current volume as percent", () => {
    render(<VoiceVolumeSliderField volume={0.75} onChange={vi.fn()} />)

    expect(screen.getByText("Громкость")).toBeInTheDocument()
    expect(screen.getByText("75%")).toBeInTheDocument()
    expect(screen.getByRole("slider")).toHaveValue("75")
  })

  it("can hide header", () => {
    render(<VoiceVolumeSliderField volume={0.5} onChange={vi.fn()} showHeader={false} />)

    expect(screen.queryByText("Громкость")).not.toBeInTheDocument()
    expect(screen.queryByText("50%")).not.toBeInTheDocument()
    expect(screen.getByRole("slider")).toHaveValue("50")
  })

  it("converts range percent value back to normalized volume", () => {
    const onChange = vi.fn()
    render(<VoiceVolumeSliderField volume={0.25} onChange={onChange} />)

    fireEvent.change(screen.getByRole("slider"), {
      target: { value: "60" },
    })

    expect(onChange).toHaveBeenCalledWith(0.6)
  })
})
