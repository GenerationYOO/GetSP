import { PageLayout } from "../../shared/components/PageLayout/PageLayout";
import { SurfaceCard } from "../../shared/components/SurfaceCard/SurfaceCard";
import { JoinSessionForm } from "../../modules/joinSession";
import { Header } from "../../shared/components/Header/Header";
import { useParams } from "react-router-dom";

export function JoinSession() {
  const { code } = useParams<{ code: string }>();

  return (
    <PageLayout>
      <Header />
      <SurfaceCard>
        <JoinSessionForm inviteCode={code} />
      </SurfaceCard>
    </PageLayout>
  );
}