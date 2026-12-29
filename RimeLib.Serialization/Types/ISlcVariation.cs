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
	/// SlcVariation, declared in FC25, FC26, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden25, Madden26.<br/>
	/// </remarks>
	public interface ISlcVariation :
		IDataContainer
	{
		/// <summary>
		/// The type of SlcVariation.SlcType, which differs between games.
		/// </summary>
		/// <remarks>
		/// FifaSlcTypeList: 'FifaSlcTypeList' from FC25, FC26.<br/>
		/// FootballSlcTypeList: 'FootballSlcTypeList' from Madden25, Madden26.<br/>
		/// </remarks>
		public union SlcTypeUnion(FifaSlcTypeList, FootballSlcTypeList);

		/// <remarks>
		/// SlcVariationSettings: 'CrowdVariationSettings' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		ICrowdVariationSettings? SlcVariationSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SlcType: 'FifaSlcTypeList' in FC25, FC26, 'FootballSlcTypeList' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Blittable in FC26, Madden26.<br/>
		/// Default: 0 in FC25, Madden25, Madden26.<br/>
		/// </remarks>
		SlcTypeUnion SlcType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
