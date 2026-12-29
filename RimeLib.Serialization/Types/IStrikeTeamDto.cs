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
	/// StrikeTeamDto, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IStrikeTeamDto :
		IDataContainer
	{
		/// <remarks>
		/// id: 'CString' in Contact.<br/>
		/// Flags: LayoutImmutable in Contact.<br/>
		/// Default: "" in Contact.<br/>
		/// </remarks>
		string id
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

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
		/// icon: 'StrikeTeamIconDto' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IStrikeTeamIconDto? icon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// level: 'Int32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		int level
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// xp: 'XpDto' in Contact.<br/>
		/// Flags: Blittable in Contact.<br/>
		/// Default: { current: 0, last: 0, next: 0 } in Contact.<br/>
		/// </remarks>
		IXpDto xp
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// specialization: 'StrikeTeamSpecializationDto' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IStrikeTeamSpecializationDto? specialization
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// equipment: 'StrikeTeamEquipmentDto' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IStrikeTeamEquipmentDto? equipment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// positiveTraits: 'StrikeTeamTraitDto[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IStrikeTeamTraitDto> positiveTraits
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// negativeTraits: 'StrikeTeamTraitDto[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IStrikeTeamTraitDto> negativeTraits
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// mission: 'StrikeTeamMissionDto' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IStrikeTeamMissionDto? mission
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// outOfDate: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool outOfDate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
