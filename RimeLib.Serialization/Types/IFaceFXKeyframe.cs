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
	/// FaceFXKeyframe, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI.<br/>
	/// </remarks>
	public interface IFaceFXKeyframe :
		ITimelineKeyframeData,
		IDataContainer
	{
		/// <remarks>
		/// Animation: 'FaceFXAnimRef' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IFaceFXAnimRef? Animation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartOffset: 'Float32' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: 0.0 in Contact, DAI.<br/>
		/// </remarks>
		float StartOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EndTime: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.0 in Contact.<br/>
		/// </remarks>
		float EndTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Time: 'Float32' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: 0.0 in Contact, DAI.<br/>
		/// </remarks>
		float Time
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Order: 'Int32' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: 0 in Contact, DAI.<br/>
		/// </remarks>
		int Order
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FaceFXFile: 'FaceFXAnimset' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IFaceFXAnimset? FaceFXFile
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimName: 'CString' in DAI.<br/>
		/// Flags: LayoutImmutable in DAI.<br/>
		/// Default: "" in DAI.<br/>
		/// </remarks>
		string AnimName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
