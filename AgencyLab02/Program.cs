namespace Agency02
{
    public static class AgencySim
    {
        public const int N = 8; //AGENTS
        public const int M = 5; //PATENTS PER AGENT

        public static void sim()
        {
            List<Agent> agents = new List<Agent>();

            for (int i = 0; i < N; i++)
            {
                char letter = (char)('A' + i);
                agents.Add(new Agent(new String(letter, 1), new Random().Next(6) + M));
            }

            int g = 0;
            List<Patent> patents = new List<Patent>();
            agents.ForEach(a =>
            {
                for (int i = 0; i < a.m_patents; i++)
                {
                    Patent p = new Patent();
                    p.name = a.target;
                    patents.Add(p);
                }
            });

            Random rand = new Random();
            patents = patents.OrderBy(x => rand.Next()).ToList();

            int patentIndex = 0;
            agents.ForEach(a =>
            {
                for (int i = 0; i < a.m_patents; i++)
                {
                    if (patentIndex < patents.Count)
                    {
                        a.Add(patents[patentIndex]);
                        patentIndex++;
                    }
                }
            });

            int f = 0;
            bool allCollected = true;
            // SIM
            do
            {
                allCollected = true;
                foreach (var agent in agents)
                {
                    if (!agent.collectedAllTargets())
                    {
                        foreach (var otherAgent in agents)
                        {
                            if (agent != otherAgent)
                            {
                                agent.communicate(otherAgent);
                            }
                        }
                        allCollected = false;
                    }
                }
            } while (!allCollected);


            agents.ForEach(a =>
            {
                Console.WriteLine("Agent. Target-name(patent type): " + a.target + " | Iterations: " + a.iterations + " | Communiations: " + a.communiations + " | Target-Size(patents N): " + a.m_patents);
                Console.WriteLine("Patents:");
                a.patents.ForEach(s => Console.WriteLine(s.ToString()));
            });
        }

        public class Agent
        {
            public int iterations { get; set; }
            public int communiations { get; set; }

            public int m_patents { get; set; }
            public string target { get; set; }
            public List<Patent> patents { get; set; }

            public Agent(string target, int m_patents)
            {
                this.patents = new List<Patent>();
                this.target = target;
                this.m_patents = m_patents;
                this.iterations = 0;
                this.communiations = 0;
            }

            public bool collectedAllTargets()
            {
                int collected = this.patents.Count(p => p.name.Equals(this.target));
                return collected >= this.m_patents;
            }


            public Patent? seekForSpecial(string target)
            {
                Patent patent = null;
                this.patents.ForEach(e =>
                {
                    if (e.name.Equals(target))
                    {
                        patent = e;
                    }
                });
                return patent;
            }

            public void communicate(Agent agent)
            {
                Console.WriteLine("Communiate " + this.target + " - " + agent.target);
                if (!this.collectedAllTargets())
                {
                    this.iterations++;
                }

                this.communiations++;
                agent.communiations++;

                Patent? patentToRemove = this.seekForSpecial(agent.target);
                Patent? patentToGet = agent.seekForSpecial(this.target);

                if (this.collectedAllTargets())
                {
                    agent.Swap(patentToGet, null);
                } else
                {
                    this.Swap(patentToRemove, patentToGet);
                    agent.Swap(patentToGet, patentToRemove);
                }
            }

            public void Swap(Patent? patentToRemove, Patent? patentToGet)
            {
                if (patentToGet != null)
                {
                    this.patents.Add(patentToGet);
                }
                if (patentToRemove != null)
                {
                    this.patents.Remove(patentToRemove);
                }
            }

            public void Add(Patent patent)
            {
                this.patents.Add(patent);
            }
        }
    }

    public class Patent
    {
        public static int IDG = 0;
        public string name { get; set; }
        public int id { get; set; }

        public Patent()
        {
            this.id = IDG++;
        }

        public string ToString()
        {
            return this.name + this.id;
        }
    }
}

class Program
{
    static void Main()
    {
        Agency02.AgencySim.sim();
    }
}