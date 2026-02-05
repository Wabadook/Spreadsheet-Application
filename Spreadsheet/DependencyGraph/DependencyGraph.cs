// Skeleton implementation by: Joe Zachary, Daniel Kopta, Travis Martin for CS 3500
// Last updated: August 2023 (small tweak to API)

using System.Collections;

namespace SpreadsheetUtilities;

/// <summary>
/// (s1,t1) is an ordered pair of strings
/// t1 depends on s1; s1 must be evaluated before t1
/// 
/// A DependencyGraph can be modeled as a set of ordered pairs of strings.  Two ordered pairs
/// (s1,t1) and (s2,t2) are considered equal if and only if s1 equals s2 and t1 equals t2.
/// Recall that sets never contain duplicates.  If an attempt is made to add an element to a 
/// set, and the element is already in the set, the set remains unchanged.
/// 
/// Given a DependencyGraph DG:
/// 
///    (1) If s is a string, the set of all strings t such that (s,t) is in DG is called dependents(s).
///        (The set of things that depend on s)    
///        
///    (2) If s is a string, the set of all strings t such that (t,s) is in DG is called dependees(s).
///        (The set of things that s depends on) 
//
// For example, suppose DG = {("a", "b"), ("a", "c"), ("b", "d"), ("d", "d")}
//     dependents("a") = {"b", "c"}
//     dependents("b") = {"d"}
//     dependents("c") = {}
//     dependents("d") = {"d"}
//     dependees("a") = {}
//     dependees("b") = {"a"}
//     dependees("c") = {"a"}
//     dependees("d") = {"b", "d"}
/// </summary>
public class DependencyGraph
{
    private Dictionary<string, HashSet<string>> dependants;
    private Dictionary<string, HashSet<string>> dependees;

    /// <summary>
    /// Creates an empty DependencyGraph.
    /// </summary>
    public DependencyGraph()
    {
        dependants = new Dictionary<string, HashSet<string>>();
        dependees = new Dictionary<string, HashSet<string>>();
    }

    /// <summary>
    /// The number of ordered pairs in the DependencyGraph.
    /// This is an example of a property.
    /// </summary>
    public int NumDependencies
    {
        get 
        {
            int pairs = 0;    

            foreach (KeyValuePair<string, HashSet<string>> entry in dependants)
            {
                string key = entry.Key;
                HashSet<string> elementOfKVPs = entry.Value;

                foreach (string s in elementOfKVPs)
                {
                    if (dependees.ContainsKey(s) && dependees[s].Contains(key))
                    {
                        pairs++;
                    }
                } 
            }

            return pairs;
        }
    }

    /// <summary>
    /// Returns the size of dependees(s),
    /// that is, the number of things that s depends on.
    /// </summary>
    public int NumDependees(string s)
    {
        if (dependants.ContainsKey(s))
        {
            return dependees[s].Count();
        } 
        else
        {
            return 0;
        }
    }

    /// <summary>
    /// Reports whether dependents(s) is non-empty.
    /// </summary>
    public bool HasDependents(string s)
    {
        if (!dependants.ContainsKey(s))
        {
            return false;
        }
        if (!dependants.ContainsKey(s) || dependants[s].Count() != 0)
        {
            return true;
        }

        return false;

    }

    /// <summary>
    /// Reports whether dependees(s) is non-empty.
    /// </summary>
    public bool HasDependees(string s)
    {
        if (!dependees.ContainsKey(s))
        {
            return false;
        }
        if (dependees[s].Count() != 0)
        {
            return true;
        }

        return false;
    
    }


    /// <summary>
    /// Enumerates dependents(s).
    /// </summary>
    public IEnumerable<string> GetDependents(string s)
    {
        dependants.TryGetValue(s, out HashSet<string>? outputHashSet);

        if (outputHashSet == null)
        {
            return Enumerable.Empty<string>();
        }
        
        return outputHashSet;
    }

    /// <summary>
    /// Enumerates dependees(s).
    /// </summary>
    public IEnumerable<string> GetDependees(string s)
    {
        dependees.TryGetValue(s, out HashSet<string>? outputHashSet);

        if (outputHashSet == null)
        {
            return Enumerable.Empty<string>();
        }

        return outputHashSet;
    }

    /// <summary>
    /// <para>Adds the ordered pair (s,t), if it doesn't exist</para>
    /// 
    /// <para>This should be thought of as:</para>   
    /// 
    ///   t depends on s
    ///
    /// </summary>
    /// <param name="s"> s must be evaluated first. T depends on S</param>
    /// <param name="t"> t cannot be evaluated until s is</param>
    public void AddDependency(string s, string t)
    {
            if (!dependants.ContainsKey(t) && !dependees.ContainsKey(s))        //If dants/dees entry doesn't exist.
            {
                dependants.Add(t, new HashSet<string>() { });                   //Make a dant entry (key t, empty set)
                dependants.Add(s, new HashSet<string>() { t });                 //Make a dant entry (key s, set add t)
                
                dependees.Add(t, new HashSet<string>() { s });                  //Make a dees entry (key t, set add s)
                dependees.Add(s, new HashSet<string>() { });                    //Make a dees entry (key s, empty set)
            }

            else if (!dependants.ContainsKey(t) && dependees.ContainsKey(s))    //If dants (key t) doesn't exist and dees (key s) exist
            {
                dependants.Add(t, new HashSet<string>() { });                   //Make a dant entry (key t, empty set)
                dependees.Add(t, new HashSet<string>() { s });                  //Make a dees entry (key t, set add s)

                dependants[s].Add(t);                                           //Add dent to to s entry
            }
            else if (dependants.ContainsKey(t) && !dependees.ContainsKey(s))    //If dants (key t) exist and dees (key s) doesn't exist
            {
                dependees.Add(s, new HashSet<string>() { });                    //Make a dees entry (key s, empty set)
                dependants.Add(s, new HashSet<string>() { t });                 //Make a dant entry (key s, set add t)

                dependees[t].Add(s);                                            //Add dees to t entry
            }
            else                                                                //If all the condtions above checked out. Then the entries exist in both dent and dees
            {
                dependees[t].Add(s);
                dependants[s].Add(t);
            }
    }

    /// <summary>
    /// Removes the ordered pair (s,t), if it exists
    /// </summary>
    /// <param name="s"></param>
    /// <param name="t"></param>
    public void RemoveDependency(string s, string t)
    {
        if (dependants.ContainsKey(t))                      //No need to check for dees of the relationship goes 2-way.
        {
            dependants[s].Remove(t);                        //Remove dant of key s.
            dependees[t].Remove(s);                         //Remove dees of key t.
        } 
    }

    /// <summary>
    /// Removes all existing ordered pairs of the form (s,r).  Then, for each
    /// t in newDependents, adds the ordered pair (s,t).
    /// </summary>
    public void ReplaceDependents(string s, IEnumerable<string> newDependents)
    {
        if (dependants.Count() > 0)
        {
            //Look into the dependents of the s, loop through to remove s from the elements of dependents.
            IEnumerable<string> dependentsList = GetDependents(s);
            foreach (string dentToLookAt in dependentsList)
            {
                RemoveDependency(s, dentToLookAt);
            }

            dependants[s].Clear();
        }
        for (int i = 0; i < newDependents.Count(); i++)             //Cycle through use AddDependency.
        {  
            AddDependency(s, newDependents.ElementAt(i));
        }

    }

    /// <summary>
    /// Removes all existing ordered pairs of the form (r,s).  Then, for each 
    /// t in newDependees, adds the ordered pair (t,s).
    /// </summary>
    public void ReplaceDependees(string s, IEnumerable<string> newDependees)
    {
        if (dependees.Count() > 0)
        {
            //Look into the dependees of the s, loop through to remove s from the elements of the depedees.
            IEnumerable<string> dependeesList = GetDependees(s);
            foreach (string deesToLookAt in dependeesList)
            {
                RemoveDependency(deesToLookAt, s);
            }

            dependees[s].Clear();
        }
        for (int i = 0; i < newDependees.Count(); i++)
        {
            AddDependency(newDependees.ElementAt(i), s);
        }
    }
}