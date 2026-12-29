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
	/// StrikeTeamMissionDto, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IStrikeTeamMissionDto :
		IDataContainer
	{
		/// <remarks>
		/// name: 'CString' in Contact.<br/>
		/// Flags: LayoutImmutable in Contact.<br/>
		/// Default: "" in Contact.<br/>
		/// </remarks>
		string name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// liveMission: 'LiveMissionDto' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		ILiveMissionDto? liveMission
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// finishTime: 'CString' in Contact.<br/>
		/// Flags: LayoutImmutable in Contact.<br/>
		/// Default: "" in Contact.<br/>
		/// </remarks>
		string finishTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// successful: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool successful
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
