import "./TaskPreview.css"
import { PageLayout } from "../../shared/components/PageLayout/PageLayout"
import { SurfaceCard } from "../../shared/components/SurfaceCard/SurfaceCard"
import { TaskPreviewWorkspace } from "../../modules/createSession"
import { Header } from "../../shared/components/Header/Header"

export function TaskPreview() {
  return (
    <PageLayout>
      <Header />
      <SurfaceCard className="taskPreviewCard">
        <TaskPreviewWorkspace />
      </SurfaceCard>
    </PageLayout >
  )
}