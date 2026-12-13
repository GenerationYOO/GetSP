import "./SessionDetails.css"
import { PageLayout } from '../../shared/components/PageLayout/PageLayout'
import { SurfaceCard } from '../../shared/components/SurfaceCard/SurfaceCard'
import { useLocation } from 'react-router-dom';
import { Header } from '../../shared/components/Header/Header';
import { SessionLobby, type SessionDetailsState } from '../../modules/sessionLobby';

export function SessionDetails() {
  const locationState = useLocation().state as SessionDetailsState | null;

  return (
    <PageLayout>
      <Header />
      <SurfaceCard className="sessionDetailsCard">
        {locationState ? (
          <SessionLobby navigationState={locationState} />
        ) : (
          <p role="alert">Не удалось загрузить данные сессии. Откройте её по ссылке-приглашению.</p>
        )}
      </SurfaceCard>
    </PageLayout>
  );
}