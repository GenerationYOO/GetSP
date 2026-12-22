import "./SessionVote.css"
import { PageLayout } from "../../shared/components/PageLayout/PageLayout";
import { SessionVoting } from "../../modules/sessionVoting/components/SessionVoting";
import { Header } from "../../shared/components/Header/Header";
import { Footer } from "../../shared/components/Footer/Footer";

export function SessionVote() {
  return (
    <div>
      <PageLayout className="sessionVotingPageLayout">
        <Header
          variant="session"
        />
        <SessionVoting />
      </PageLayout>
      <Footer />
    </div>
  );
}