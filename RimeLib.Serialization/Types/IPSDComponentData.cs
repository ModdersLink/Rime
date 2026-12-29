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
	/// PSDComponentData, declared in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
	/// </remarks>
	public interface IPSDComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// PSDAssets: 'PSDComponentAssetInput[]' in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		IList<IPSDComponentAssetInput> PSDAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AppearanceItemTagHash: 'UInt32' in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, FC25, Kingston, Madden25, Talladega, Blittable in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		uint AppearanceItemTagHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
