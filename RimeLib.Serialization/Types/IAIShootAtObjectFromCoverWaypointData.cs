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
	/// AIShootAtObjectFromCoverWaypointData, declared in MOHW.
	/// </summary>
	/// <remarks>
	/// Flags: Class in MOHW.<br/>
	/// </remarks>
	public interface IAIShootAtObjectFromCoverWaypointData :
		ICoverWaypointData
	{
		/// <remarks>
		/// ShootAtTaskData: 'AIShootAtObjectTaskData' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IAIShootAtObjectTaskData ShootAtTaskData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CoverFireType: 'CoverFireType' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		CoverFireType CoverFireType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProgressionMode: 'DataContainer' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		new IDataContainer? ProgressionMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AllowedToPlayPeeks: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		new bool AllowedToPlayPeeks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideCoverIdleWaitTimes: 'Boolean' in MOHW.<br/>
		/// Flags: Blittable | LayoutImmutable in MOHW.<br/>
		/// </remarks>
		new bool OverrideCoverIdleWaitTimes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideCoverIdleWaitTimeUntilFirstPeek: 'FloatRange' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		new IFloatRange OverrideCoverIdleWaitTimeUntilFirstPeek
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideCoverIdleWaitTimeBetweenPeeks: 'FloatRange' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		new IFloatRange OverrideCoverIdleWaitTimeBetweenPeeks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
