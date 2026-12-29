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
	/// AchievementSetData, declared in Excalibur, Genesis, Jupiter, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Jupiter, Roboto.<br/>
	/// </remarks>
	public interface IAchievementSetData :
		IDataContainerPolicyAsset,
		IAsset
	{
		/// <remarks>
		/// Achievements: 'AchievementData[]' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IList<IAchievementData?> Achievements
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OriginGOSExpansionPackEntitlements: 'Achievement_OriginGOSEntitlement[]' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IList<IAchievement_OriginGOSEntitlement> OriginGOSExpansionPackEntitlements
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NameStringId: 'CString' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: "" in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		string NameStringId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DescriptionStringId: 'CString' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: "" in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		string DescriptionStringId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OriginGOSExpansionPackReleaseDate: 'UInt64' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: 0 in Excalibur, Roboto.<br/>
		/// </remarks>
		ulong OriginGOSExpansionPackReleaseDate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OriginGOSExpansionPackId: 'Int32' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Roboto.<br/>
		/// Default: 0 in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		int OriginGOSExpansionPackId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Image: 'TextureAsset' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// </remarks>
		ITextureAsset? Image
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
