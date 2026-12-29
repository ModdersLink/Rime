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
	/// PersistenceWeaponConfigurationSetup, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface IPersistenceWeaponConfigurationSetup :
		IAsset
	{
		/// <remarks>
		/// RankGateList: 'RankGateListAsset' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IRankGateListAsset? RankGateList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RankScoringAxiomTemplate: 'PersistenceStatAxiomTemplate' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IPersistenceStatAxiomTemplate? RankScoringAxiomTemplate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DogTagAxiomTemplate: 'PersistenceStatAxiomTemplate' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IPersistenceStatAxiomTemplate? DogTagAxiomTemplate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpecialAssigmentsSvgImage: 'SvgImage' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		ISvgImage? SpecialAssigmentsSvgImage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SpecialAssigmentsImage: 'TextureAsset' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		ITextureAsset? SpecialAssigmentsImage
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatCategoryPlaceholder: 'StatCategoryData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IStatCategoryData? StatCategoryPlaceholder
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeScopes: 'WeaponSpecialAssignmentTimeScopesSetup' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { Default: null, InOneLife: null, InOneRound: null } in Casablanca.<br/>
		/// </remarks>
		IWeaponSpecialAssignmentTimeScopesSetup TimeScopes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AxiomTemplates: 'PersistenceStatAxiomTemplates[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IPersistenceStatAxiomTemplates?> AxiomTemplates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
