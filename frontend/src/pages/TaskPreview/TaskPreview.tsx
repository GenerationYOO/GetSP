import "./TaskPreview.css"
import { PageLayout } from "../../shared/components/PageLayout/PageLayout"
import { SurfaceCard } from "../../shared/components/SurfaceCard/SurfaceCard"
import { TaskPreviewWorkspace } from "../../modules/createSession"
import { Header } from "../../shared/components/Header/Header"
import { Footer } from "../../shared/components/Footer/Footer"

export function TaskPreview() {
  return (
    <div>
      <PageLayout className="taskPreviewPageLayout">
        <Header />
        <SurfaceCard className="taskPreviewCard">
          <TaskPreviewWorkspace />
        </SurfaceCard>
      </PageLayout >
      <Footer/>
    </div>
  )
}