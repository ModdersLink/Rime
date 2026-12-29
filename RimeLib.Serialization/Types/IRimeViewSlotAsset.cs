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
	/// RimeViewSlotAsset, declared in Beyond, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
	/// </remarks>
	public interface IRimeViewSlotAsset :
		IViewSlotAsset
	{
		/// <remarks>
		/// ScreenData: 'RimeScreenData' in Beyond, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		IRimeScreenData? ScreenData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ViewId: 'LocalPlayerViewId' in Beyond, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Kingston, Madden25, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Talladega.<br/>
		/// </remarks>
		LocalPlayerViewId ViewId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderPass: 'RimeScreenRenderingPass' in Beyond, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Kingston, Madden25, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 2 in Beyond, Kingston, Talladega, 4 in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25.<br/>
		/// </remarks>
		RimeScreenRenderingPass RenderPass
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateOrder: 'Int32' in Beyond, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, FC25, Kingston, Madden25, Talladega, Blittable in Dingo, Dingo_1.0.32.5, FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Beyond, Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Kingston, Madden25, Talladega.<br/>
		/// </remarks>
		int UpdateOrder
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
