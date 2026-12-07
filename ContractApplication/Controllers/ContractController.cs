using ContractApplication.Models;
using ContractApplication.Repositories;
using ContractApplication.Repositories.Interfaces;
using System.Diagnostics;
using System.Diagnostics.Contracts;
using Contract = ContractApplication.Models.Contract;

namespace ContractApplication.Controllers
{
    internal class ContractController
    {
        private readonly ContractRepository contractRepository;
        private readonly UserRepository userRepository;

        public ContractController()
        {
            contractRepository = new ContractRepository();
            userRepository = new UserRepository();
        }

        public Result GetContractById(int contractId)
        {
            try
            {
                var contract = contractRepository.FindById(contractId);

                if (contract == null)
                    return new Result(false, "Sopimusta ei löytynyt.");

                return new Result<Contract>(contract, true);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return new Result(false, "Sopimuksen haku epäonnistui.");
            }
        }

        public Result GetRentersContracts()
        {
            try
            {
                if (!Session.UserId.HasValue)
                    return new Result(false, "Kirjaudu sisään!");

                var contracts = contractRepository.GetRentersContracts(Session.UserId.Value);
                return new Result<List<Contract>>(contracts, true);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return new Result(false, "Sopimuksen haku epäonnistui.");
            }
        }

        public Result GetAllContracts()
        {
            try
            {
                var contracts = contractRepository.GetAll();
                return new Result<List<Contract>>(contracts, true);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return new Result(false, "Tapahtui virhe sopimuksia hakiessa.");
            }
        }

        public Result CreateContract(string title, int userId, List<ContractBlock> contractBlocks)
        {
            try
            {
                var createdContract = contractRepository.Create(title, userId, contractBlocks);
                return new Result<Contract>(createdContract, true);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return new Result(false, "Sopimuksen luonti ei onnistunut, yritä uudelleen.");
            }
        }

        public Result EditContract(int contractId, string title, List<ContractBlock> contractBlocks)
        {
            try
            {
                contractRepository.Update(contractId, title, contractBlocks);
                return new Result(true);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return new Result(false, "Sopimuksen muokkaus ei onnistunut, yritä uudelleen.");
            }
        }

        public Result InviteReviewers(int contractId, List<ContractInvitation> invitations)
        {
            var contract = contractRepository.FindById(contractId);

            if (contract == null)
                return new Result(false, "Sopimusta ei löytynyt.");

            if (Session.UserId != contract.UserId)
                return new Result(false, "Vain sopimuksen luoja voi kutsuja tarkastajia.");

            if (invitations == null || invitations.Count == 0)
                return new Result(false, "Ei kutsuja lähetettäväksi.");

            try
            {
                var approvers = contractRepository.GetApproversByContractId(contractId);
                bool hasBeenApproved = approvers.Any() && approvers.All(a => a.ApprovalStatus == ApprovalStatus.Approved);

                foreach (var invitation in invitations)
                {
                    var userToInvite = userRepository.FindById(invitation.UserId);

                    if (userToInvite == null )
                        return new Result(false, "Käyttäjää ei löytynyt.");

                    if (userToInvite.Type == UserType.External)
                    {
                        if (!hasBeenApproved)
                            return new Result(false, "Kaikki sisäiset käyttäjät eivät ole vielä hyväksyneet sopimusta.");
                    }
                }

                contractRepository.InviteReviewers(contractId, invitations);
                contractRepository.UpdateStatus(contractId, ContractStatus.InReview);
                return new Result(true);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return new Result(false, "Tarkastajien kutsuminen epäonnistui, yritä myöhemmin uudelleen.");
            }
        }

        public Result GetInternalUsersWithInvitations(int contractId)
        {
            try
            {
                var users = contractRepository.GetInternalUsersWithInvitations(contractId);
                return new Result<List<UserWithInvitation>>(users, true);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return new Result(false, "Tapahtui virhe käyttäjiä hakiessa.");
            }
        }

        public Result GetApproversByContractId(int contractId)
        {
            try
            {
                var approvers = contractRepository.GetApproversByContractId(contractId);
                return new Result<List<Approver>>(approvers, true);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return new Result(false, "Tapahtui virhe käyttäjiä hakiessa.");
            }
        }

        public Result ApproveContract(int contractId)
        {
            try
            {
                contractRepository.AcceptContract(contractId);

                var approvers = contractRepository.GetApproversByContractId(contractId);

                if (approvers.Any() && approvers.All(a => a.ApprovalStatus == ApprovalStatus.Approved))
                    contractRepository.UpdateStatus(contractId, ContractStatus.Approved);

                return new Result(true);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return new Result(false, "Tapahtui virhe sopimusta hyväksyessä.");
            }
        }

        public Result RejectContract(int contractId)
        {
            try
            {
                contractRepository.RejectContract(contractId);
                contractRepository.UpdateStatus(contractId, ContractStatus.Rejected);
                return new Result(true);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return new Result(false, "Tapahtui virhe sopimusta hylätessä.");
            }
        }

        public Result AcceptInvitation(int invitationId)
        {
            try
            {
                contractRepository.AcceptInvitation(invitationId);
                return new Result(true);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return new Result(false, "Tapahtui virhe kutsua hyväksyessä.");
            }
        }

        public Result RejectInvitation(int invitationId)
        {
            try
            {
                contractRepository.RejectInvitation(invitationId);
                return new Result(true);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return new Result(false, "Tapahtui virhe kutsua hylätessä.");
            }
        }

        public Result GetContractInvitationsByUserId(int userId)
        {
            try
            {
                var invitations = contractRepository.GetInvitationsByUserId(userId);
                return new Result<List<ContractInvitation>>(invitations, true);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return new Result(false, "Tapahtui virhe sopimuskutsuja hakiessa.");
            }
        }
    }
}
