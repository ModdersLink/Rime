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
	/// MaterialRelationEnvDecalData, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IMaterialRelationEnvDecalData :
		IPhysicsMaterialRelationPropertyData
	{
		/// <summary>
		/// The type of MaterialRelationEnvDecalData.Decal, which differs between games.
		/// </summary>
		/// <remarks>
		/// IEnvironmentDecalVolumeTemplateBaseData?: 'EnvironmentDecalVolumeTemplateBaseData' from Dingo, Dingo_1.0.32.5.<br/>
		/// IEnvironmentDecalVolumeTemplateData?: 'EnvironmentDecalVolumeTemplateData' from FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		public union DecalUnion(IEnvironmentDecalVolumeTemplateBaseData?, IEnvironmentDecalVolumeTemplateData?);

		/// <remarks>
		/// Decal: 'EnvironmentDecalVolumeTemplateBaseData' in Dingo, Dingo_1.0.32.5, 'EnvironmentDecalVolumeTemplateData' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		DecalUnion Decal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
