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
	/// LinearMediaBillboardFeedEntityData, declared in Incom, Pamplona, Tunguska, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Pamplona, Tunguska, Walrus.<br/>
	/// </remarks>
	public interface ILinearMediaBillboardFeedEntityData :
		IEntityData
	{
		/// <remarks>
		/// EmittingChannel: 'Int32' in Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Default: 0 in Incom, Pamplona, Tunguska, Walrus.<br/>
		/// </remarks>
		int EmittingChannel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextureCodes: 'LinearMediaLODCodes[]' in Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Flags: none in Incom, Pamplona, Tunguska, Walrus.<br/>
		/// </remarks>
		IList<ILinearMediaLODCodes> TextureCodes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LinearMediaBillboardAsset: 'LMSBillboardAsset' in Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Flags: none in Incom, Pamplona, Tunguska, Walrus.<br/>
		/// </remarks>
		ILMSBillboardAsset? LinearMediaBillboardAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExternalTime: 'Float32' in Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Default: 0.0 in Incom, Pamplona, Tunguska, Walrus.<br/>
		/// </remarks>
		float ExternalTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartOnLoad: 'Boolean' in Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Default: true in Incom, Pamplona, Tunguska, Walrus.<br/>
		/// </remarks>
		bool StartOnLoad
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Loop: 'Boolean' in Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Default: true in Incom, Pamplona, Tunguska, Walrus.<br/>
		/// </remarks>
		bool Loop
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumSpeakers: 'UInt32' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: 2 in Pamplona.<br/>
		/// </remarks>
		uint NumSpeakers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubresourceIndices: 'Int32[]' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IList<int> SubresourceIndices
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
