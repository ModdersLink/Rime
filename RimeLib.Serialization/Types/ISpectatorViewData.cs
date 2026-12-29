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
	/// SpectatorViewData, declared in Havana, PVZGW1, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, PVZGW1, Warsaw.<br/>
	/// </remarks>
	public interface ISpectatorViewData :
		IAsset
	{
		/// <remarks>
		/// Priority: 'Int32' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Warsaw.<br/>
		/// Default: 1 in Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		int Priority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ViewIndex: 'Int32' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Warsaw.<br/>
		/// Default: 0 in Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		int ViewIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ViewComponents: 'SpectatorViewComponentData[]' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		IList<ISpectatorViewComponentData?> ViewComponents
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowSpectatorCameraInput: 'Boolean' in Havana, PVZGW1, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Warsaw.<br/>
		/// Default: false in Havana, PVZGW1, Warsaw.<br/>
		/// </remarks>
		bool AllowSpectatorCameraInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
