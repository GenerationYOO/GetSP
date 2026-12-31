import "./ProgressBar.css"

type ProgressBarProps = {
  max: number;
  value: number;
  height?: number;
}

export function ProgressBar({ max, value, height = 8 }: ProgressBarProps) {
  return (
    <div className="progressBarContainer">
      <div className="progressBarFill"
        style={{
          width: `${(value / max) * 100}%`,
          height: `${height}px`
        }}>
      </div>
    </div >
  )
}