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
	/// UILevelLoadGameModeData, declared in Havana, PVZGW1, PVZGW2, PVZGW3, Talladega, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Havana, PVZGW1, PVZGW2, PVZGW3, Talladega, Warsaw.<br/>
	/// </remarks>
	public interface IUILevelLoadGameModeData
	{
		/// <remarks>
		/// DefaultCameraTransform: 'LinearTransform' in Havana.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Havana.<br/>
		/// </remarks>
		ILinearTransform DefaultCameraTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameModeIdentifier: 'CString' in Havana, PVZGW1, PVZGW2, PVZGW3, Talladega, Warsaw.<br/>
		/// Flags: LayoutImmutable in Havana, PVZGW1, PVZGW2, PVZGW3, Talladega, Warsaw.<br/>
		/// Default: "" in Havana, PVZGW1, PVZGW2, PVZGW3, Talladega, Warsaw.<br/>
		/// </remarks>
		string GameModeIdentifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PackageIdentifier: 'UInt32' in Havana, PVZGW1, PVZGW2, PVZGW3, Talladega, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, PVZGW2, PVZGW3, Talladega, Warsaw.<br/>
		/// Default: 0 in Havana, PVZGW1, PVZGW2, PVZGW3, Talladega, Warsaw.<br/>
		/// </remarks>
		uint PackageIdentifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackgroundImagesPath: 'CString[]' in Havana, PVZGW1, PVZGW2, PVZGW3, Talladega, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, PVZGW2, PVZGW3, Talladega, Warsaw.<br/>
		/// </remarks>
		IList<string> BackgroundImagesPath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoadingVoiceoverPath: 'CString' in Havana.<br/>
		/// Flags: LayoutImmutable in Havana.<br/>
		/// Default: "" in Havana.<br/>
		/// </remarks>
		string LoadingVoiceoverPath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconData: 'UILevelLoadIconData[]' in Havana, PVZGW1, PVZGW2, PVZGW3, Talladega, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, PVZGW2, PVZGW3, Talladega, Warsaw.<br/>
		/// </remarks>
		IList<IUILevelLoadIconData> IconData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
