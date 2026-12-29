///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// ClassRankDataInfo, declared in Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Walrus.<br/>
	/// </remarks>
	public interface IClassRankDataInfo :
		IDataContainer
	{
		/// <remarks>
		/// ClassRanks: 'ClassRank[]' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IList<IClassRank?> ClassRanks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExperienceTable: 'UInt32[]' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IList<uint> ExperienceTable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SkillpointTable: 'UInt32[]' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IList<uint> SkillpointTable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExperienceNeeded: 'UInt32[]' in Walrus.<br/>
		/// Flags: none in Walrus.<br/>
		/// </remarks>
		IList<uint> ExperienceNeeded
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxPrestigeRank: 'UInt32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 0 in Walrus.<br/>
		/// </remarks>
		uint MaxPrestigeRank
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExperiencePerPrestigeRank: 'UInt32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 1 in Walrus.<br/>
		/// </remarks>
		uint ExperiencePerPrestigeRank
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxNonPrestigeRank: 'UInt32' in Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Walrus.<br/>
		/// Default: 0 in Walrus.<br/>
		/// </remarks>
		uint MaxNonPrestigeRank
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
